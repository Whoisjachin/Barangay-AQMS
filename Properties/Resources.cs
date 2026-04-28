namespace BrgyAQMS.Properties;

internal static class Resources
{
    private static readonly Image? EyeOpen = BrgyAQMS.Helpers.ResourceLoader.Load("eye.png");
    private static readonly Image? EyeClosed = BrgyAQMS.Helpers.ResourceLoader.Load("eye-off.png");

    // Dashboard icons (White, Teal, Gold)
    private static readonly Image? DashboardWhite = BrgyAQMS.Helpers.ResourceLoader.Load("nav_dashboard_white.png");
    private static readonly Image? DashboardTeal = BrgyAQMS.Helpers.ResourceLoader.Load("nav_dashboard_teal.png");
    private static readonly Image? DashboardGold = BrgyAQMS.Helpers.ResourceLoader.Load("nav_dashboard_gold.png");

    // Users icons (White, Teal, Gold)
    private static readonly Image? UsersWhite = BrgyAQMS.Helpers.ResourceLoader.Load("nav_users_white.png");
    private static readonly Image? UsersTeal = BrgyAQMS.Helpers.ResourceLoader.Load("nav_users_teal.png");
    private static readonly Image? UsersGold = BrgyAQMS.Helpers.ResourceLoader.Load("nav_users_gold.png");

    // Queue icons (White, Teal, Gold)
    private static readonly Image? QueueWhite = BrgyAQMS.Helpers.ResourceLoader.Load("nav_queue_white.png");
    private static readonly Image? QueueTeal = BrgyAQMS.Helpers.ResourceLoader.Load("nav_queue_teal.png");
    private static readonly Image? QueueGold = BrgyAQMS.Helpers.ResourceLoader.Load("nav_queue_gold.png");

    // Appointment icons (White, Teal, Gold)
    private static readonly Image? AppointmentWhite = BrgyAQMS.Helpers.ResourceLoader.Load("nav_appointment_white.png");
    private static readonly Image? AppointmentTeal = BrgyAQMS.Helpers.ResourceLoader.Load("nav_appointment_teal.png");
    private static readonly Image? AppointmentGold = BrgyAQMS.Helpers.ResourceLoader.Load("nav_appointment_gold.png");

    // Credit/Transactions icons (White, Teal, Gold)
    private static readonly Image? CreditWhite = BrgyAQMS.Helpers.ResourceLoader.Load("nav_credit_white.png");
    private static readonly Image? CreditTeal = BrgyAQMS.Helpers.ResourceLoader.Load("nav_credit_teal.png");
    private static readonly Image? CreditGold = BrgyAQMS.Helpers.ResourceLoader.Load("nav_credit_gold.png");

    // Barangay icons (White, Teal, Gold)
    private static readonly Image? BarangayWhite = BrgyAQMS.Helpers.ResourceLoader.Load("nav_barangay_white.png");
    private static readonly Image? BarangayTeal = BrgyAQMS.Helpers.ResourceLoader.Load("nav_barangay_teal.png");
    private static readonly Image? BarangayGold = BrgyAQMS.Helpers.ResourceLoader.Load("nav_barangay_gold.png");

    // Reports icons (White, Teal, Gold)
    private static readonly Image? ReportsWhite = BrgyAQMS.Helpers.ResourceLoader.Load("nav_reports_white.png");
    private static readonly Image? ReportsTeal = BrgyAQMS.Helpers.ResourceLoader.Load("nav_reports_teal.png");
    private static readonly Image? ReportsGold = BrgyAQMS.Helpers.ResourceLoader.Load("nav_reports_gold.png");

    // Menu icons (White)
    private static readonly Image? MenuWhite = BrgyAQMS.Helpers.ResourceLoader.Load("nav_menu_white.png");

    // Settings icons (White, Teal, Gold)
    private static readonly Image? SettingsWhite = BrgyAQMS.Helpers.ResourceLoader.Load("nav_settings_white.png");
    private static readonly Image? SettingsTeal = BrgyAQMS.Helpers.ResourceLoader.Load("nav_settings_teal.png");
    private static readonly Image? SettingsGold = BrgyAQMS.Helpers.ResourceLoader.Load("nav_settings_gold.png");

    // Dashboard stat icons
    private static readonly Image? CalendarPlusGold = BrgyAQMS.Helpers.ResourceLoader.Load("calendar_plus_gold.png");
    private static readonly Image? ServerBluegray = BrgyAQMS.Helpers.ResourceLoader.Load("server_bluegray.png");
    private static readonly Image? HistoryPurple = BrgyAQMS.Helpers.ResourceLoader.Load("history_purple.png");
    private static readonly Image? WalletGreen = BrgyAQMS.Helpers.ResourceLoader.Load("wallet_green.png");

    // Settings section icons
    private static readonly Image? IconBuilding = BrgyAQMS.Helpers.ResourceLoader.Load("icon_building.png");
    private static readonly Image? IconShield = BrgyAQMS.Helpers.ResourceLoader.Load("icon_shield.png");
    private static readonly Image? IconInfo = BrgyAQMS.Helpers.ResourceLoader.Load("icon_info.png");
    private static readonly Image? IconList = BrgyAQMS.Helpers.ResourceLoader.Load("icon_list.png");
    private static readonly Image? IconGlobe = BrgyAQMS.Helpers.ResourceLoader.Load("icon_globe.png");
    private static readonly Image? IconPalette = BrgyAQMS.Helpers.ResourceLoader.Load("icon_palette.png");

    // System logo
    private static readonly Image? SystemLogo = BrgyAQMS.Helpers.ResourceLoader.Load("1. System Logo_App Icon.png");

    public static Image? eye_open => EyeOpen;
    public static Image? eye_closed => EyeClosed;

    // Dashboard
    public static Image? dashboard_white => DashboardWhite;
    public static Image? dashboard_teal => DashboardTeal;
    public static Image? dashboard_gold => DashboardGold;

    // Users
    public static Image? users_white => UsersWhite;
    public static Image? users_teal => UsersTeal;
    public static Image? users_gold => UsersGold;

    // Queue
    public static Image? queue_white => QueueWhite;
    public static Image? queue_teal => QueueTeal;
    public static Image? queue_gold => QueueGold;

    // Appointments
    public static Image? appointment_white => AppointmentWhite;
    public static Image? appointment_teal => AppointmentTeal;
    public static Image? appointment_gold => AppointmentGold;

    // Credit/Transactions
    public static Image? credit_white => CreditWhite;
    public static Image? credit_teal => CreditTeal;
    public static Image? credit_gold => CreditGold;

    // Barangay
    public static Image? barangay_white => BarangayWhite;
    public static Image? barangay_teal => BarangayTeal;
    public static Image? barangay_gold => BarangayGold;

    // Reports
    public static Image? reports_white => ReportsWhite;
    public static Image? reports_teal => ReportsTeal;
    public static Image? reports_gold => ReportsGold;

    // Menu
    public static Image? menu_white => MenuWhite;

    // Settings
    public static Image? settings_white => SettingsWhite;
    public static Image? settings_teal => SettingsTeal;
    public static Image? settings_gold => SettingsGold;

    // Dashboard stats
    public static Image? calendar_plus_gold => CalendarPlusGold;
    public static Image? server_bluegray => ServerBluegray;
    public static Image? history_purple => HistoryPurple;
    public static Image? wallet_green => WalletGreen;

    // Settings section icons
    public static Image? icon_building => IconBuilding;
    public static Image? icon_shield => IconShield;
    public static Image? icon_info => IconInfo;
    public static Image? icon_list => IconList;
    public static Image? icon_globe => IconGlobe;
    public static Image? icon_palette => IconPalette;

    // System logo
    public static Image? system_logo => SystemLogo;
}
