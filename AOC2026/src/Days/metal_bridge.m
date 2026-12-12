#import <Foundation/Foundation.h>
#import <Metal/Metal.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>

typedef struct {
    int32_t operationCode;
    int32_t conditionCode;
    int64_t operand;
    int64_t conditionalOperand;
} GPUInstruction;

uint64_t solve(
    const char* shaderPath,
    const GPUInstruction* instructions,
    uint32_t instrCnt,
    int64_t mnv,
    int64_t mxv)
{
    @autoreleasepool {
        id<MTLDevice> device = MTLCreateSystemDefaultDevice();
        if (!device) {
            fprintf(stderr, "Metal device not found.\n");
            exit(1);
        }

        NSError* error = nil;
        NSString* path = [NSString stringWithUTF8String:shaderPath];
        NSString* source = [NSString stringWithContentsOfFile:path
                                                     encoding:NSUTF8StringEncoding
                                                        error:&error];
        if (!source) {
            fprintf(stderr, "Failed to read shader at %s: %s\n",
                    shaderPath,
                    error.localizedDescription.UTF8String);
            exit(1);
        }

        id<MTLLibrary> library = [device newLibraryWithSource:source options:nil error:&error];
        if (!library) {
            fprintf(stderr, "Shader compile error: %s\n", error.localizedDescription.UTF8String);
            exit(1);
        }

        id<MTLFunction> fn = [library newFunctionWithName:@"evaluate_range"];
        if (!fn) {
            fprintf(stderr, "Kernel function 'evaluate_range' not found.\n");
            exit(1);
        }

        id<MTLComputePipelineState> pipeline = [device newComputePipelineStateWithFunction:fn error:&error];
        if (!pipeline) {
            fprintf(stderr, "Pipeline error: %s\n", error.localizedDescription.UTF8String);
            exit(1);
        }

        id<MTLCommandQueue> queue = [device newCommandQueue];

        const uint64_t CHUNK_SIZE = 2000000000ULL;
        const uint64_t ITEMS_PER_THREAD = 64ULL;
        const uint64_t TG_SIZE = 256ULL;
        const uint64_t MAX_THREADS = (CHUNK_SIZE + ITEMS_PER_THREAD - 1ULL) / ITEMS_PER_THREAD;
        const uint64_t MAX_TGS = (MAX_THREADS + TG_SIZE - 1ULL) / TG_SIZE;

        id<MTLBuffer> instrBuf = [device newBufferWithBytes:instructions
                                                     length:sizeof(GPUInstruction) * instrCnt
                                                    options:MTLResourceStorageModeShared];
        id<MTLBuffer> partialBuf = [device newBufferWithLength:sizeof(uint64_t) * MAX_TGS
                                                       options:MTLResourceStorageModeShared];

        uint64_t totalMatches = 0;
        uint64_t totalSpan = (uint64_t)(mxv - mnv) + 1ULL;
        uint64_t processed = 0;
        uint64_t chunkIdx = 0;

        printf("[GPU] Device: %s | Range: [%lld, %lld] (%llu candidates)\n",
               device.name.UTF8String, mnv, mxv, totalSpan);
        fflush(stdout);

        NSDate* startTime = [NSDate date];

        for (int64_t base = mnv; base <= mxv; ) {
            uint32_t count = 0;

            @autoreleasepool {
                uint64_t remaining = (uint64_t)(mxv - base) + 1ULL;
                count = (uint32_t)(remaining < CHUNK_SIZE ? remaining : CHUNK_SIZE);
                uint64_t numThreads = (count + ITEMS_PER_THREAD - 1ULL) / ITEMS_PER_THREAD;
                uint64_t numTgs = (numThreads + TG_SIZE - 1ULL) / TG_SIZE;

                id<MTLCommandBuffer> cmd = [queue commandBuffer];
                id<MTLComputeCommandEncoder> enc = [cmd computeCommandEncoder];

                [enc setComputePipelineState:pipeline];
                [enc setBuffer:instrBuf offset:0 atIndex:0];
                [enc setBytes:&instrCnt length:sizeof(uint32_t) atIndex:1];
                [enc setBytes:&base length:sizeof(int64_t) atIndex:2];
                [enc setBytes:&count length:sizeof(uint32_t) atIndex:3];
                [enc setBuffer:partialBuf offset:0 atIndex:4];

                MTLSize gridSize = MTLSizeMake(numTgs * TG_SIZE, 1, 1);
                MTLSize tgDim = MTLSizeMake(TG_SIZE, 1, 1);
                [enc dispatchThreads:gridSize threadsPerThreadgroup:tgDim];
                [enc endEncoding];

                [cmd commit];
                [cmd waitUntilCompleted];

                if (cmd.status != MTLCommandBufferStatusCompleted) {
                    fprintf(stderr, "GPU command buffer failed at base=%lld (Matches so far: %llu, status %lu): %s\n",
                            base,
                            totalMatches,
                            (unsigned long)cmd.status,
                            cmd.error ? cmd.error.localizedDescription.UTF8String : "unknown");
                    fflush(stderr);
                    exit(1);
                }

                uint64_t* partials = (uint64_t*)partialBuf.contents;
                for (uint64_t i = 0; i < numTgs; i++) {
                    totalMatches += partials[i];
                }
            }

            processed += count;
            chunkIdx++;
            if (chunkIdx % 50 == 0 || processed == totalSpan) {
                double elapsed = -[startTime timeIntervalSinceNow];
                double rate = processed / elapsed;
                double etaSec = (totalSpan - processed) / rate;
                if (processed == totalSpan) {
                    printf("[GPU] 100.00%% | Matches: %llu | %.2fB/s | DONE\n",
                           totalMatches,
                           rate / 1e9);
                } else {
                    int64_t nextBase = base + (int64_t)count;
                    printf("[GPU] %.2f%% | NextBase: %lld | Matches: %llu | %.2fB/s | ETA: %.1f min\n",
                           (100.0 * processed) / totalSpan,
                           nextBase,
                           totalMatches,
                           rate / 1e9,
                           etaSec / 60.0);
                }
                fflush(stdout);
            }

            if (base > mxv - (int64_t)count) break;
            base += (int64_t)count;
        }

        return totalMatches;
    }
}
