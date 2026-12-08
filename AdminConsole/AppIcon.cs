namespace OliveBranchBakes
{
    internal static class AppIcon
    {
        private const string ResourceName = "OliveBranchBakes.AppIcon.ico";

        public static Icon? Load()
        {
            using Stream? stream = typeof(AppIcon).Assembly.GetManifestResourceStream(ResourceName);
            return stream is null ? null : new Icon(stream);
        }

        public static void ApplyTo(Form form)
        {
            Icon? icon = Load();
            if (icon is not null)
                form.Icon = icon;
        }
    }
}
