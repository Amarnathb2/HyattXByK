namespace Hyatt.Models
{
    public class PointsForParadiseViewModel
    {
        public string Title { get; set; } = string.Empty;

        public static PointsForParadiseViewModel GetViewModel(Hyatt.PointsForParadise pointsForParadise)
        {
            return new PointsForParadiseViewModel
            {
                Title = pointsForParadise.Title
            };
        }
    }
}
