public interface IInitializeAds
{
    int Priority { get; set; }
    void Initialize();
}