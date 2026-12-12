#include <metal_stdlib>
using namespace metal;

struct GPUInstruction {
    int operationCode;
    int conditionCode;
    long operand;
    long conditionalOperand;
};

kernel void evaluate_range(
    device const GPUInstruction* instructions [[buffer(0)]],
    constant uint& instrCnt                   [[buffer(1)]],
    constant long& baseAcc                    [[buffer(2)]],
    constant uint& count                      [[buffer(3)]],
    device ulong* partialCounts               [[buffer(4)]],
    uint gid                                  [[thread_position_in_grid]],
    uint tid                                  [[thread_index_in_threadgroup]],
    uint tgid                                 [[threadgroup_position_in_grid]],
    uint simd_lane_id                         [[thread_index_in_simdgroup]],
    uint simd_group_id                        [[simdgroup_index_in_threadgroup]],
    uint simd_groups                          [[simdgroups_per_threadgroup]])
{
    threadgroup uint sharedCounts[32];

    ulong startOffset = (ulong)gid * 64UL;
    uint hit = 0u;

    if (startOffset + 64UL <= (ulong)count) {
        long base = baseAcc + (long)startOffset;
        for (uint k = 0u; k < 64u; k += 2u) {
            long acc0 = base + (long)k;
            long acc1 = acc0 + 1L;

            acc0 = (acc0 > 80739620978108L) ? (160663089953198L - acc0) : acc0; acc1 = (acc1 > 80739620978108L) ? (160663089953198L - acc1) : acc1;
            acc0 = (acc0 > -27582340634089L) ? (acc0 + 3328557010888L) : acc0; acc1 = (acc1 > -27582340634089L) ? (acc1 + 3328557010888L) : acc1;
            acc0 = 50729570574116L - acc0; acc1 = 50729570574116L - acc1;
            acc0 = (acc0 > 25239830001979L) ? (acc0 + -57670811963069L) : acc0; acc1 = (acc1 > 25239830001979L) ? (acc1 + -57670811963069L) : acc1;
            acc0 = (acc0 < -3501132317618L) ? (-6941241389865L - acc0) : acc0; acc1 = (acc1 < -3501132317618L) ? (-6941241389865L - acc1) : acc1;
            acc0 = (acc0 > 10825587271963L) ? (21736571774220L - acc0) : acc0; acc1 = (acc1 > 10825587271963L) ? (21736571774220L - acc1) : acc1;
            acc0 = (acc0 > 5931389922951L) ? (acc0 + 9432953661L) : acc0; acc1 = (acc1 > 5931389922951L) ? (acc1 + 9432953661L) : acc1;
            acc0 = 7492702218442L - acc0; acc1 = 7492702218442L - acc1;
            acc0 = (acc0 > 3745267233708L) ? (acc0 + -7091466155050L) : acc0; acc1 = (acc1 > 3745267233708L) ? (acc1 + -7091466155050L) : acc1;
            acc0 = (acc0 < -2299298759626L) ? (acc0 + -133239930531L) : acc0; acc1 = (acc1 < -2299298759626L) ? (acc1 + -133239930531L) : acc1;
            acc0 += -341L; acc1 += -341L;
            acc0 = (acc0 > 118514615630L) ? (267996131998L - acc0) : acc0; acc1 = (acc1 > 118514615630L) ? (267996131998L - acc1) : acc1;
            acc0 = (acc0 < -2140989923900L) ? (acc0 + -99541078935L) : acc0; acc1 = (acc1 < -2140989923900L) ? (acc1 + -99541078935L) : acc1;
            acc0 += -341L; acc1 += -341L;
            acc0 = (acc0 < -2838050010031L) ? (acc0 + -44562146131L) : acc0; acc1 = (acc1 < -2838050010031L) ? (acc1 + -44562146131L) : acc1;
            acc0 = -3496287587815L - acc0; acc1 = -3496287587815L - acc1;
            acc0 = (acc0 < -3031107676969L) ? (acc0 + -42800438605L) : acc0; acc1 = (acc1 < -3031107676969L) ? (acc1 + -42800438605L) : acc1;
            acc0 = (acc0 < -1769494561006L) ? (-3539088027281L - acc0) : acc0; acc1 = (acc1 < -1769494561006L) ? (-3539088027281L - acc1) : acc1;
            acc0 = -1637607400095L - acc0; acc1 = -1637607400095L - acc1;
            acc0 = (acc0 > -1659005324251L) ? (acc0 + 149952346814L) : acc0; acc1 = (acc1 > -1659005324251L) ? (acc1 + 149952346814L) : acc1;
            acc0 = -1487655052598L - acc0; acc1 = -1487655052598L - acc1;
            acc0 = (acc0 > -938113547636L) ? (acc0 + 71662332292L) : acc0; acc1 = (acc1 > -938113547636L) ? (acc1 + 71662332292L) : acc1;
            acc0 = -1415992719449L - acc0; acc1 = -1415992719449L - acc1;
            acc0 = (acc0 < -704278572104L) ? (-1415992719367L - acc0) : acc0; acc1 = (acc1 < -704278572104L) ? (-1415992719367L - acc1) : acc1;
            acc0 = (acc0 > -519549067410L) ? (acc0 + 101934401814L) : acc0; acc1 = (acc1 > -519549067410L) ? (acc1 + 101934401814L) : acc1;
            acc0 = (acc0 < -211139541456L) ? (acc0 + -105953729705L) : acc0; acc1 = (acc1 < -211139541456L) ? (acc1 + -105953729705L) : acc1;
            acc0 = (acc0 < -180838179519L) ? (acc0 + 623482023114L) : acc0; acc1 = (acc1 < -180838179519L) ? (acc1 + 623482023114L) : acc1;
            acc0 = 263605929266L - acc0; acc1 = 263605929266L - acc1;
            acc0 = (acc0 < -11853011751L) ? (acc0 + -19897443678L) : acc0; acc1 = (acc1 < -11853011751L) ? (acc1 + -19897443678L) : acc1;
            acc0 += -859L; acc1 += -859L;
            acc0 = (acc0 > 122587806069L) ? (acc0 + -322087316340L) : acc0; acc1 = (acc1 > 122587806069L) ? (acc1 + -322087316340L) : acc1;
            acc0 = (acc0 < -39410758268L) ? (-78378832215L - acc0) : acc0; acc1 = (acc1 < -39410758268L) ? (-78378832215L - acc1) : acc1;
            acc0 = (acc0 > 115480745464L) ? (acc0 + 17467009490L) : acc0; acc1 = (acc1 > 115480745464L) ? (acc1 + 17467009490L) : acc1;
            acc0 = 99490147309L - acc0; acc1 = 99490147309L - acc1;
            acc0 = (acc0 < -35708291826L) ? (acc0 + -10631344463L) : acc0; acc1 = (acc1 < -35708291826L) ? (acc1 + -10631344463L) : acc1;
            acc0 += 997L; acc1 += 997L;
            acc0 = (acc0 > 44466973229L) ? (88858805524L - acc0) : acc0; acc1 = (acc1 > 44466973229L) ? (88858805524L - acc1) : acc1;
            acc0 = (acc0 < -2453418630L) ? (acc0 + 46371673501L) : acc0; acc1 = (acc1 < -2453418630L) ? (acc1 + 46371673501L) : acc1;
            acc0 = 41573480109L - acc0; acc1 = 41573480109L - acc1;
            acc0 = (acc0 < 37195410204L) ? (acc0 + -3538420341L) : acc0; acc1 = (acc1 < 37195410204L) ? (acc1 + -3538420341L) : acc1;
            acc0 += 585L; acc1 += 585L;
            acc0 = (acc0 > 16842735932L) ? (acc0 + 4682421015L) : acc0; acc1 = (acc1 > 16842735932L) ? (acc1 + 4682421015L) : acc1;
            acc0 = 42717481847L - acc0; acc1 = 42717481847L - acc1;
            acc0 = (acc0 > 21354698024L) ? (acc0 + -26912613378L) : acc0; acc1 = (acc1 > 21354698024L) ? (acc1 + -26912613378L) : acc1;
            acc0 = (acc0 > 2527657598L) ? (acc0 + 398136211L) : acc0; acc1 = (acc1 > 2527657598L) ? (acc1 + 398136211L) : acc1;
            acc0 = (acc0 < 8280312123L) ? (acc0 + -436149270L) : acc0; acc1 = (acc1 < 8280312123L) ? (acc1 + -436149270L) : acc1;
            acc0 = (acc0 > -1066722793L) ? (acc0 + 2368809156L) : acc0; acc1 = (acc1 > -1066722793L) ? (acc1 + 2368809156L) : acc1;
            acc0 = (acc0 > 9133044039L) ? (18135664399L - acc0) : acc0; acc1 = (acc1 > 9133044039L) ? (18135664399L - acc1) : acc1;
            acc0 += -63L; acc1 += -63L;
            acc0 = (acc0 > 1425042471L) ? (2921675130L - acc0) : acc0; acc1 = (acc1 > 1425042471L) ? (2921675130L - acc1) : acc1;
            acc0 = -4623222451L - acc0; acc1 = -4623222451L - acc1;
            acc0 = (acc0 < -2324993327L) ? (-4623223024L - acc0) : acc0; acc1 = (acc1 < -2324993327L) ? (-4623223024L - acc1) : acc1;
            acc0 = (acc0 < 44650471L) ? (acc0 + -113238972L) : acc0; acc1 = (acc1 < 44650471L) ? (acc1 + -113238972L) : acc1;
            acc0 += 603L; acc1 += 603L;
            acc0 = (acc0 > -2376586769L) ? (acc0 + 26259494L) : acc0; acc1 = (acc1 > -2376586769L) ? (acc1 + 26259494L) : acc1;
            acc0 = (acc0 < -1789055287L) ? (acc0 + -82967699L) : acc0; acc1 = (acc1 < -1789055287L) ? (acc1 + -82967699L) : acc1;
            acc0 = (acc0 < -545887117L) ? (acc0 + 1934041067L) : acc0; acc1 = (acc1 < -545887117L) ? (acc1 + 1934041067L) : acc1;
            acc0 = 855057738L - acc0; acc1 = 855057738L - acc1;
            acc0 += 328L; acc1 += 328L;
            acc0 = (acc0 > 33925739L) ? (acc0 + 92237388L) : acc0; acc1 = (acc1 > 33925739L) ? (acc1 + 92237388L) : acc1;
            acc0 += -909L; acc1 += -909L;
            acc0 = (acc0 > -270662133L) ? (acc0 + 165493577L) : acc0; acc1 = (acc1 > -270662133L) ? (acc1 + 165493577L) : acc1;
            acc0 = (acc0 > 556393308L) ? (1112786617L - acc0) : acc0; acc1 = (acc1 > 556393308L) ? (1112786617L - acc1) : acc1;
            acc0 += -322L; acc1 += -322L;
            acc0 = (acc0 < 13588885L) ? (27177769L - acc0) : acc0; acc1 = (acc1 < 13588885L) ? (27177769L - acc1) : acc1;
            acc0 = (acc0 > 72786111L) ? (acc0 + 19893962L) : acc0; acc1 = (acc1 > 72786111L) ? (acc1 + 19893962L) : acc1;
            acc0 += 859L; acc1 += 859L;
            acc0 = 589878169L - acc0; acc1 = 589878169L - acc1;
            acc0 = (acc0 > 295917422L) ? (acc0 + -279673876L) : acc0; acc1 = (acc1 > 295917422L) ? (acc1 + -279673876L) : acc1;
            acc0 += -950L; acc1 += -950L;
            acc0 = 310203778L - acc0; acc1 = 310203778L - acc1;
            acc0 += -907L; acc1 += -907L;
            acc0 = (acc0 > 154814636L) ? (acc0 + -140785905L) : acc0; acc1 = (acc1 > 154814636L) ? (acc1 + -140785905L) : acc1;
            acc0 = (acc0 > 67826035L) ? (acc0 + 3240779L) : acc0; acc1 = (acc1 > 67826035L) ? (acc1 + 3240779L) : acc1;
            acc0 = (acc0 < 88223021L) ? (acc0 + -13361746L) : acc0; acc1 = (acc1 < 88223021L) ? (acc1 + -13361746L) : acc1;
            acc0 = (acc0 > 48085385L) ? (acc0 + 3480550L) : acc0; acc1 = (acc1 > 48085385L) ? (acc1 + 3480550L) : acc1;
            acc0 += -765L; acc1 += -765L;
            acc0 = (acc0 > 81387439L) ? (162774879L - acc0) : acc0; acc1 = (acc1 > 81387439L) ? (162774879L - acc1) : acc1;
            acc0 = (acc0 > 40884021L) ? (acc0 + -40464610L) : acc0; acc1 = (acc1 > 40884021L) ? (acc1 + -40464610L) : acc1;
            acc0 = (acc0 > 226760L) ? (acc0 + 2242436L) : acc0; acc1 = (acc1 > 226760L) ? (acc1 + 2242436L) : acc1;
            acc0 = 44401491L - acc0; acc1 = 44401491L - acc1;
            acc0 = (acc0 < 33830398L) ? (acc0 + -608954L) : acc0; acc1 = (acc1 < 33830398L) ? (acc1 + -608954L) : acc1;
            acc0 = (acc0 > 21947389L) ? (acc0 + -21205611L) : acc0; acc1 = (acc1 > 21947389L) ? (acc1 + -21205611L) : acc1;
            acc0 = (acc0 > 6076381L) ? (acc0 + 1474610L) : acc0; acc1 = (acc1 > 6076381L) ? (acc1 + 1474610L) : acc1;
            acc0 = (acc0 < 11431928L) ? (acc0 + -2308064L) : acc0; acc1 = (acc1 < 11431928L) ? (acc1 + -2308064L) : acc1;
            acc0 = (acc0 > 10876757L) ? (21753515L - acc0) : acc0; acc1 = (acc1 > 10876757L) ? (21753515L - acc1) : acc1;
            acc0 = (acc0 > 4586894L) ? (acc0 + -6266020L) : acc0; acc1 = (acc1 > 4586894L) ? (acc1 + -6266020L) : acc1;
            acc0 = (acc0 > 1464972L) ? (2929945L - acc0) : acc0; acc1 = (acc1 > 1464972L) ? (2929945L - acc1) : acc1;
            acc0 += 848L; acc1 += 848L;
            acc0 = -213819L - acc0; acc1 = -213819L - acc1;
            acc0 = (acc0 > 455058L) ? (acc0 + 146190L) : acc0; acc1 = (acc1 > 455058L) ? (acc1 + 146190L) : acc1;
            acc0 = (acc0 < -34839L) ? (acc0 + 1641499L) : acc0; acc1 = (acc1 < -34839L) ? (acc1 + 1641499L) : acc1;
            acc0 += -311L; acc1 += -311L;
            acc0 = (acc0 > 786776L) ? (1573553L - acc0) : acc0; acc1 = (acc1 > 786776L) ? (1573553L - acc1) : acc1;
            acc0 = 747432L - acc0; acc1 = 747432L - acc1;
            acc0 = (acc0 > 373269L) ? (746539L - acc0) : acc0; acc1 = (acc1 > 373269L) ? (746539L - acc1) : acc1;
            acc0 = (acc0 > 79250L) ? (acc0 + 3489L) : acc0; acc1 = (acc1 > 79250L) ? (acc1 + 3489L) : acc1;
            acc0 += -312L; acc1 += -312L;
            acc0 = 337281L - acc0; acc1 = 337281L - acc1;
            acc0 = (acc0 > 15626L) ? (acc0 + 19501L) : acc0; acc1 = (acc1 > 15626L) ? (acc1 + 19501L) : acc1;
            acc0 = 356412L - acc0; acc1 = 356412L - acc1;
            acc0 = (acc0 > 177159L) ? (acc0 + -216935L) : acc0; acc1 = (acc1 > 177159L) ? (acc1 + -216935L) : acc1;
            acc0 = (acc0 > 89565L) ? (acc0 + 7838L) : acc0; acc1 = (acc1 > 89565L) ? (acc1 + 7838L) : acc1;
            acc0 += -311L; acc1 += -311L;
            acc0 = (acc0 > 149854L) ? (acc0 + 2704L) : acc0; acc1 = (acc1 > 149854L) ? (acc1 + 2704L) : acc1;
            acc0 = (acc0 < 119307L) ? (acc0 + -21388L) : acc0; acc1 = (acc1 < 119307L) ? (acc1 + -21388L) : acc1;
            acc0 = 126936L - acc0; acc1 = 126936L - acc1;
            acc0 = (acc0 > 63460L) ? (acc0 + -124447L) : acc0; acc1 = (acc1 > 63460L) ? (acc1 + -124447L) : acc1;
            acc0 = (acc0 > 969L) ? (acc0 + -62724L) : acc0; acc1 = (acc1 > 969L) ? (acc1 + -62724L) : acc1;
            acc0 = (acc0 < -61937L) ? (acc0 + -5098L) : acc0; acc1 = (acc1 < -61937L) ? (acc1 + -5098L) : acc1;
            acc0 = -61549L - acc0; acc1 = -61549L - acc1;
            acc0 = (acc0 > -5657L) ? (acc0 + 52L) : acc0; acc1 = (acc1 > -5657L) ? (acc1 + 52L) : acc1;
            acc0 = (acc0 < -30271L) ? (-60543L - acc0) : acc0; acc1 = (acc1 < -30271L) ? (-60543L - acc1) : acc1;
            acc0 = -27075L - acc0; acc1 = -27075L - acc1;
            acc0 += -772L; acc1 += -772L;
            acc0 = -27027L - acc0; acc1 = -27027L - acc1;
            acc0 += 177L; acc1 += 177L;
            acc0 = -25738L - acc0; acc1 = -25738L - acc1;
            acc0 = (acc0 < -12847L) ? (acc0 + 16384L) : acc0; acc1 = (acc1 < -12847L) ? (acc1 + 16384L) : acc1;
            acc0 += 890L; acc1 += 890L;
            acc0 = (acc0 < -3765L) ? (acc0 + 8192L) : acc0; acc1 = (acc1 < -3765L) ? (acc1 + 8192L) : acc1;
            acc0 = 1294L - acc0; acc1 = 1294L - acc1;
            acc0 += 51L; acc1 += 51L;
            acc0 = 1880L - acc0; acc1 = 1880L - acc1;
            acc0 += -130L; acc1 += -130L;
            acc0 = 2428L - acc0; acc1 = 2428L - acc1;
            acc0 = (acc0 > 1692L) ? (3385L - acc0) : acc0; acc1 = (acc1 > 1692L) ? (3385L - acc1) : acc1;
            acc0 += 230L; acc1 += 230L;
            acc0 = 336L - acc0; acc1 = 336L - acc1;
            acc0 += -315L; acc1 += -315L;
            acc0 = (acc0 < 147L) ? (293L - acc0) : acc0; acc1 = (acc1 < 147L) ? (293L - acc1) : acc1;
            acc0 = (acc0 > 1170L) ? (2341L - acc0) : acc0; acc1 = (acc1 > 1170L) ? (2341L - acc1) : acc1;
            acc0 = 1092L - acc0; acc1 = 1092L - acc1;
            acc0 += 499L; acc1 += 499L;
            acc0 = (acc0 > 932L) ? (acc0 + -512L) : acc0; acc1 = (acc1 > 932L) ? (acc1 + -512L) : acc1;
            acc0 = (acc0 < 677L) ? (1353L - acc0) : acc0; acc1 = (acc1 < 677L) ? (1353L - acc1) : acc1;
            acc0 = 1303L - acc0; acc1 = 1303L - acc1;
            acc0 += 324L; acc1 += 324L;
            acc0 = (acc0 > 822L) ? (acc0 + -128L) : acc0; acc1 = (acc1 > 822L) ? (acc1 + -128L) : acc1;
            acc0 = 797L - acc0; acc1 = 797L - acc1;
            acc0 = (acc0 > 38L) ? (acc0 + -64L) : acc0; acc1 = (acc1 > 38L) ? (acc1 + -64L) : acc1;
            acc0 = (acc0 > 6L) ? (acc0 + -32L) : acc0; acc1 = (acc1 > 6L) ? (acc1 + -32L) : acc1;
            acc0 += 986L; acc1 += 986L;
            acc0 = 1632L - acc0; acc1 = 1632L - acc1;
            acc0 += 360L; acc1 += 360L;
            acc0 = 2015L - acc0; acc1 = 2015L - acc1;
            acc0 += 499L; acc1 += 499L;
            acc0 = (acc0 < 1499L) ? (acc0 + 16L) : acc0; acc1 = (acc1 < 1499L) ? (acc1 + 16L) : acc1;
            acc0 = 3681L - acc0; acc1 = 3681L - acc1;
            acc0 = (acc0 > 2174L) ? (4349L - acc0) : acc0; acc1 = (acc1 > 2174L) ? (4349L - acc1) : acc1;
            acc0 += 561L; acc1 += 561L;
            acc0 = 5341L - acc0; acc1 = 5341L - acc1;
            acc0 = (acc0 < 2610L) ? (acc0 + 4L) : acc0; acc1 = (acc1 < 2610L) ? (acc1 + 4L) : acc1;
            acc0 = (acc0 > 2611L) ? (acc0 + -2L) : acc0; acc1 = (acc1 > 2611L) ? (acc1 + -2L) : acc1;
            acc0 += -627L; acc1 += -627L;
            acc0 = 3657L - acc0; acc1 = 3657L - acc1;
            acc0 = (acc0 > 1673L) ? (acc0 + -1L) : acc0; acc1 = (acc1 > 1673L) ? (acc1 + -1L) : acc1;
            acc0 += -449L; acc1 += -449L;
            acc0 = 3250L - acc0; acc1 = 3250L - acc1;
            if (acc0 == 2026L) hit += 1u;
            if (acc1 == 2026L) hit += 1u;
        }
    } else if (startOffset < (ulong)count) {
        uint n = (uint)((ulong)count - startOffset);
        long startAcc = baseAcc + (long)startOffset;
        for (uint k = 0u; k < n; k++) {
            long acc = startAcc + (long)k;

            acc = (acc > 80739620978108L) ? (160663089953198L - acc) : acc;
            acc = (acc > -27582340634089L) ? (acc + 3328557010888L) : acc;
            acc = 50729570574116L - acc;
            acc = (acc > 25239830001979L) ? (acc + -57670811963069L) : acc;
            acc = (acc < -3501132317618L) ? (-6941241389865L - acc) : acc;
            acc = (acc > 10825587271963L) ? (21736571774220L - acc) : acc;
            acc = (acc > 5931389922951L) ? (acc + 9432953661L) : acc;
            acc = 7492702218442L - acc;
            acc = (acc > 3745267233708L) ? (acc + -7091466155050L) : acc;
            acc = (acc < -2299298759626L) ? (acc + -133239930531L) : acc;
            acc = acc + -341L;
            acc = (acc > 118514615630L) ? (267996131998L - acc) : acc;
            acc = (acc < -2140989923900L) ? (acc + -99541078935L) : acc;
            acc = acc + -341L;
            acc = (acc < -2838050010031L) ? (acc + -44562146131L) : acc;
            acc = -3496287587815L - acc;
            acc = (acc < -3031107676969L) ? (acc + -42800438605L) : acc;
            acc = (acc < -1769494561006L) ? (-3539088027281L - acc) : acc;
            acc = -1637607400095L - acc;
            acc = (acc > -1659005324251L) ? (acc + 149952346814L) : acc;
            acc = -1487655052598L - acc;
            acc = (acc > -938113547636L) ? (acc + 71662332292L) : acc;
            acc = -1415992719449L - acc;
            acc = (acc < -704278572104L) ? (-1415992719367L - acc) : acc;
            acc = (acc > -519549067410L) ? (acc + 101934401814L) : acc;
            acc = (acc < -211139541456L) ? (acc + -105953729705L) : acc;
            acc = (acc < -180838179519L) ? (acc + 623482023114L) : acc;
            acc = 263605929266L - acc;
            acc = (acc < -11853011751L) ? (acc + -19897443678L) : acc;
            acc = acc + -859L;
            acc = (acc > 122587806069L) ? (acc + -322087316340L) : acc;
            acc = (acc < -39410758268L) ? (-78378832215L - acc) : acc;
            acc = (acc > 115480745464L) ? (acc + 17467009490L) : acc;
            acc = 99490147309L - acc;
            acc = (acc < -35708291826L) ? (acc + -10631344463L) : acc;
            acc = acc + 997L;
            acc = (acc > 44466973229L) ? (88858805524L - acc) : acc;
            acc = (acc < -2453418630L) ? (acc + 46371673501L) : acc;
            acc = 41573480109L - acc;
            acc = (acc < 37195410204L) ? (acc + -3538420341L) : acc;
            acc = acc + 585L;
            acc = (acc > 16842735932L) ? (acc + 4682421015L) : acc;
            acc = 42717481847L - acc;
            acc = (acc > 21354698024L) ? (acc + -26912613378L) : acc;
            acc = (acc > 2527657598L) ? (acc + 398136211L) : acc;
            acc = (acc < 8280312123L) ? (acc + -436149270L) : acc;
            acc = (acc > -1066722793L) ? (acc + 2368809156L) : acc;
            acc = (acc > 9133044039L) ? (18135664399L - acc) : acc;
            acc = acc + -63L;
            acc = (acc > 1425042471L) ? (2921675130L - acc) : acc;
            acc = -4623222451L - acc;
            acc = (acc < -2324993327L) ? (-4623223024L - acc) : acc;
            acc = (acc < 44650471L) ? (acc + -113238972L) : acc;
            acc = acc + 603L;
            acc = (acc > -2376586769L) ? (acc + 26259494L) : acc;
            acc = (acc < -1789055287L) ? (acc + -82967699L) : acc;
            acc = (acc < -545887117L) ? (acc + 1934041067L) : acc;
            acc = 855057738L - acc;
            acc = acc + 328L;
            acc = (acc > 33925739L) ? (acc + 92237388L) : acc;
            acc = acc + -909L;
            acc = (acc > -270662133L) ? (acc + 165493577L) : acc;
            acc = (acc > 556393308L) ? (1112786617L - acc) : acc;
            acc = acc + -322L;
            acc = (acc < 13588885L) ? (27177769L - acc) : acc;
            acc = (acc > 72786111L) ? (acc + 19893962L) : acc;
            acc = acc + 859L;
            acc = 589878169L - acc;
            acc = (acc > 295917422L) ? (acc + -279673876L) : acc;
            acc = acc + -950L;
            acc = 310203778L - acc;
            acc = acc + -907L;
            acc = (acc > 154814636L) ? (acc + -140785905L) : acc;
            acc = (acc > 67826035L) ? (acc + 3240779L) : acc;
            acc = (acc < 88223021L) ? (acc + -13361746L) : acc;
            acc = (acc > 48085385L) ? (acc + 3480550L) : acc;
            acc = acc + -765L;
            acc = (acc > 81387439L) ? (162774879L - acc) : acc;
            acc = (acc > 40884021L) ? (acc + -40464610L) : acc;
            acc = (acc > 226760L) ? (acc + 2242436L) : acc;
            acc = 44401491L - acc;
            acc = (acc < 33830398L) ? (acc + -608954L) : acc;
            acc = (acc > 21947389L) ? (acc + -21205611L) : acc;
            acc = (acc > 6076381L) ? (acc + 1474610L) : acc;
            acc = (acc < 11431928L) ? (acc + -2308064L) : acc;
            acc = (acc > 10876757L) ? (21753515L - acc) : acc;
            acc = (acc > 4586894L) ? (acc + -6266020L) : acc;
            acc = (acc > 1464972L) ? (2929945L - acc) : acc;
            acc = acc + 848L;
            acc = -213819L - acc;
            acc = (acc > 455058L) ? (acc + 146190L) : acc;
            acc = (acc < -34839L) ? (acc + 1641499L) : acc;
            acc = acc + -311L;
            acc = (acc > 786776L) ? (1573553L - acc) : acc;
            acc = 747432L - acc;
            acc = (acc > 373269L) ? (746539L - acc) : acc;
            acc = (acc > 79250L) ? (acc + 3489L) : acc;
            acc = acc + -312L;
            acc = 337281L - acc;
            acc = (acc > 15626L) ? (acc + 19501L) : acc;
            acc = 356412L - acc;
            acc = (acc > 177159L) ? (acc + -216935L) : acc;
            acc = (acc > 89565L) ? (acc + 7838L) : acc;
            acc = acc + -311L;
            acc = (acc > 149854L) ? (acc + 2704L) : acc;
            acc = (acc < 119307L) ? (acc + -21388L) : acc;
            acc = 126936L - acc;
            acc = (acc > 63460L) ? (acc + -124447L) : acc;
            acc = (acc > 969L) ? (acc + -62724L) : acc;
            acc = (acc < -61937L) ? (acc + -5098L) : acc;
            acc = -61549L - acc;
            acc = (acc > -5657L) ? (acc + 52L) : acc;
            acc = (acc < -30271L) ? (-60543L - acc) : acc;
            acc = -27075L - acc;
            acc = acc + -772L;
            acc = -27027L - acc;
            acc = acc + 177L;
            acc = -25738L - acc;
            acc = (acc < -12847L) ? (acc + 16384L) : acc;
            acc = acc + 890L;
            acc = (acc < -3765L) ? (acc + 8192L) : acc;
            acc = 1294L - acc;
            acc = acc + 51L;
            acc = 1880L - acc;
            acc = acc + -130L;
            acc = 2428L - acc;
            acc = (acc > 1692L) ? (3385L - acc) : acc;
            acc = acc + 230L;
            acc = 336L - acc;
            acc = acc + -315L;
            acc = (acc < 147L) ? (293L - acc) : acc;
            acc = (acc > 1170L) ? (2341L - acc) : acc;
            acc = 1092L - acc;
            acc = acc + 499L;
            acc = (acc > 932L) ? (acc + -512L) : acc;
            acc = (acc < 677L) ? (1353L - acc) : acc;
            acc = 1303L - acc;
            acc = acc + 324L;
            acc = (acc > 822L) ? (acc + -128L) : acc;
            acc = 797L - acc;
            acc = (acc > 38L) ? (acc + -64L) : acc;
            acc = (acc > 6L) ? (acc + -32L) : acc;
            acc = acc + 986L;
            acc = 1632L - acc;
            acc = acc + 360L;
            acc = 2015L - acc;
            acc = acc + 499L;
            acc = (acc < 1499L) ? (acc + 16L) : acc;
            acc = 3681L - acc;
            acc = (acc > 2174L) ? (4349L - acc) : acc;
            acc = acc + 561L;
            acc = 5341L - acc;
            acc = (acc < 2610L) ? (acc + 4L) : acc;
            acc = (acc > 2611L) ? (acc + -2L) : acc;
            acc = acc + -627L;
            acc = 3657L - acc;
            acc = (acc > 1673L) ? (acc + -1L) : acc;
            acc = acc + -449L;
            acc = 3250L - acc;
            if (acc == 2026L) hit += 1u;
        }
    }

    hit = simd_sum(hit);
    if (simd_lane_id == 0u) {
        sharedCounts[simd_group_id] = hit;
    }
    threadgroup_barrier(mem_flags::mem_threadgroup);

    if (tid == 0u) {
        ulong total = 0UL;
        for (uint s = 0u; s < simd_groups; s++) {
            total += (ulong)sharedCounts[s];
        }
        partialCounts[tgid] = total;
    }
}
