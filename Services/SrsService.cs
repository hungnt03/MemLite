namespace MemLite.Services
{
    public class SrsService : ISrsService
    {
        public (int intervalDays, double easeFactor, int reviewCount, DateTime nextReviewDate)
            UpdateSrs(int intervalDays, double easeFactor, int reviewCount, int quality)
        {
            // Quality 0-5: 5=hoàn toàn đúng, 0=sai hoàn toàn
            // Nếu quality < 3 → reset interval
            if (quality < 3)
            {
                intervalDays = 1;
                reviewCount = 0;
                easeFactor = Math.Max(1.3, easeFactor - 0.2);
            }
            else
            {
                reviewCount += 1;
                if (reviewCount == 1)
                    intervalDays = 1;
                else if (reviewCount == 2)
                    intervalDays = 6;
                else
                    intervalDays = (int)Math.Round(intervalDays * easeFactor);

                // Cập nhật EaseFactor
                easeFactor = easeFactor + 0.1 - (5 - quality) * (0.08 + (5 - quality) * 0.02);
                easeFactor = Math.Max(1.3, easeFactor);
            }

            var nextReviewDate = DateTime.UtcNow.AddDays(intervalDays);

            return (intervalDays, easeFactor, reviewCount, nextReviewDate);
        }
    }

    public interface ISrsService
    {
        /// <summary>
        /// Cập nhật SRS cho từ vừa review
        /// </summary>
        /// <param name="intervalDays">Khoảng cách ngày hiện tại</param>
        /// <param name="easeFactor">Ease Factor hiện tại</param>
        /// <param name="reviewCount">Số lần review đã thực hiện</param>
        /// <param name="quality">0-5: đánh giá hiệu quả nhớ (5=đúng hoàn toàn, 0=sai hoàn toàn)</param>
        /// <param name="nextReviewDate">Ngày review tiếp theo (out)</param>
        /// <returns>Tuple mới: (IntervalDays, EaseFactor, ReviewCount)</returns>
        (int intervalDays, double easeFactor, int reviewCount, DateTime nextReviewDate)
            UpdateSrs(int intervalDays, double easeFactor, int reviewCount, int quality);
    }
}
