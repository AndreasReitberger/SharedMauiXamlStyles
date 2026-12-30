using AndreasReitberger.Shared.Core.Documentation;

namespace AndreasReitberger.Shared.Licenses
{
    public partial class LicenseManager
    {
        readonly List<LibraryInfo> libraryInfos = new()
        {
            new LibraryInfo("Material Design Icons (Google)", "https://github.com/google/material-design-icons", "", "Apache License 2.0", "https://github.com/google/material-design-icons/blob/master/LICENSE", stateChanged: false),
            new LibraryInfo("Material Design Icons (Pictogrammers)", "https://github.com/Templarian/MaterialDesign-Webfont", "", "Pictogrammers Free License", "https://github.com/Templarian/MaterialDesign-Webfont/blob/master/LICENSE", stateChanged: false),
            new LibraryInfo("Tabler Icons", "https://github.com/tabler/tabler-icons", "", "MIT", "https://github.com/tabler/tabler-icons/blob/main/LICENSE", stateChanged: false),
            new LibraryInfo("IconFont.Maui.MaterialDesignIcons", "https://github.com/jfversluis/IconFont.Maui.MaterialDesignIcons", "", "MIT", "https://github.com/jfversluis/IconFont.Maui.MaterialDesignIcons/blob/main/LICENSE", stateChanged: false),
            new LibraryInfo("IconFont.Maui.MaterialDesignWebIcons", "https://github.com/AndreasReitberger/IconFont.Maui.MaterialDesignWebIcons", "", "MIT", "https://github.com/AndreasReitberger/IconFont.Maui.MaterialDesignWebIcons/blob/main/LICENSE", stateChanged: false),
            new LibraryInfo("IconFont.Maui.TablerIcons", "https://github.com/jfversluis/IconFont.Maui.TablerIcons", "", "MIT", "https://github.com/jfversluis/IconFont.Maui.TablerIcons/blob/main/LICENSE", stateChanged: false),
            new LibraryInfo("Montserrat (Google Font)", "https://fonts.google.com/specimen/Montserrat", "", "Open Font License", "https://scripts.sil.org/cms/scripts/page.php?site_id=nrsi&id=OFL", stateChanged: false),
        };

        public List<LibraryInfo> Libraries => libraryInfos;

    }
}
