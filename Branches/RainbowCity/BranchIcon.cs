namespace OliveBranchBakes.Branches.RainbowCity
{
    public static class BranchIcon
    {
        private const string ResourceName = "RainbowCity.BranchIcon.ico";

        public static Icon Load()
        {
            using (Stream stream = typeof(BranchIcon).Assembly.GetManifestResourceStream(ResourceName))
            {
                return stream == null ? null : new Icon(stream);
            }
        }
    }
}
