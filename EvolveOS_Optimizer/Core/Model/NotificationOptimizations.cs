// Copyright (c) 2026 EvolveOS Software
// Licensed under the MIT License.

using Microsoft.Win32;

namespace EvolveOS_Optimizer.Core.Model;

public static class NotificationOptimizations
{
    public static SettingGroup GetNotificationOptimizations()
    {
        return new SettingGroup
        {
            Name = "Notifications",
            FeatureId = FeatureIds.Notifications,
            Settings = new List<SettingDefinition>
            {
                new SettingDefinition
                {
                    Id = "windows-pushnotifications",
                    IsSubjectivePreference = true,
                    Name = "Show Notifications",
                    Description = "Get notifications from apps and other senders in Windows",
                    InputType = InputType.Toggle,
                    Icon = "BellAlert",
                    RestartService = "WpnUserService*",
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\PushNotifications",
                            ValueName = "ToastEnabled",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-sound",
                    IsSubjectivePreference = true,
                    Name = "Allow notifications to play sounds",
                    Description = "Play audio alerts when notifications arrive from apps and system senders",
                    Icon = "VolumeHigh",
                    InputType = InputType.Toggle,
                    ParentSettingId = "windows-pushnotifications",
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings",
                            ValueName = "NOC_GLOBAL_SETTING_ALLOW_NOTIFICATION_SOUND",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-toast-above-lock",
                    IsSubjectivePreference = true,
                    Name = "Show notifications on the lock screen",
                    Description = "Display toast notifications on the lock screen when your device is locked",
                    Icon = "CellphoneLock",
                    InputType = InputType.Toggle,
                    ParentSettingId = "windows-pushnotifications",
                    Dependencies = new List<SettingDependency>
                    {
                        new SettingDependency
                        {
                            DependencyType = SettingDependencyType.RequiresEnabled,
                            DependentSettingId = "notifications-toast-above-lock",
                            RequiredSettingId = "privacy-lock-screen",
                            RequiredModule = "PrivacyOptimizations",
                        },
                    },
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings",
                            ValueName = "NOC_GLOBAL_SETTING_ALLOW_TOASTS_ABOVE_LOCK",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\PushNotifications",
                            ValueName = "LockScreenToastEnabled",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-critical-toast-above-lock",
                    IsSubjectivePreference = true,
                    Name = "Show reminders and incoming VoIP calls on the lock screen",
                    Description = "Display critical notifications like reminders and VoIP calls when your device is locked",
                    Icon = "PhoneAlert",
                    InputType = InputType.Toggle,
                    ParentSettingId = "windows-pushnotifications",
                    Dependencies = new List<SettingDependency>
                    {
                        new SettingDependency
                        {
                            DependencyType = SettingDependencyType.RequiresEnabled,
                            DependentSettingId = "notifications-critical-toast-above-lock",
                            RequiredSettingId = "privacy-lock-screen",
                            RequiredModule = "PrivacyOptimizations",
                        },
                    },
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings",
                            ValueName = "NOC_GLOBAL_SETTING_ALLOW_CRITICAL_TOASTS_ABOVE_LOCK",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-show-bell-icon",
                    IsSubjectivePreference = true,
                    Name = "Show notification bell icon",
                    Description = "Display the notification bell icon in the system tray",
                    Icon = "BellCheck",
                    InputType = InputType.Toggle,
                    ParentSettingId = "windows-pushnotifications",
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced",
                            ValueName = "ShowNotificationIcon",
                            RecommendedValue = 0,
                            EnabledValue = [1],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-welcome-experience",
                    Name = "Show the Windows welcome experience after updates",
                    Description = "Show what's new and suggested after updates and when signed in",
                    GroupName = "Additional Settings",
                    Icon = "HumanGreeting",
                    InputType = InputType.Toggle,
                    Dependencies = new List<SettingDependency>
                    {
                        new SettingDependency
                        {
                            DependencyType = SettingDependencyType.RequiresValueBeforeAnyChange,
                            DependentSettingId = "notifications-welcome-experience",
                            RequiredSettingId = "privacy-ads-promotional-master",
                            RequiredModule = "PrivacyOptimizations",
                            RequiredValue = "Custom",
                        },
                    },
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                            ValueName = "SubscribedContent-310093Enabled",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-system-setting-engagement",
                    Name = "Suggest ways to get the most out of Windows and finish setting up this device",
                    Description = "Show suggestions to help you complete device setup and optimize Windows features",
                    GroupName = "Additional Settings",
                    Icon = "AutoFix",
                    InputType = InputType.Toggle,
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement",
                            ValueName = "ScoobeSystemSettingEnabled",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-tips-suggestions",
                    Name = "Get tips and suggestions when using Windows",
                    Description = "Show helpful tips and suggestions while using Windows",
                    GroupName = "Additional Settings",
                    Icon = "LightbulbOnOutline",
                    InputType = InputType.Toggle,
                    Dependencies = new List<SettingDependency>
                    {
                        new SettingDependency
                        {
                            DependencyType = SettingDependencyType.RequiresValueBeforeAnyChange,
                            DependentSettingId = "notifications-tips-suggestions",
                            RequiredSettingId = "privacy-ads-promotional-master",
                            RequiredModule = "PrivacyOptimizations",
                            RequiredValue = "Custom",
                        },
                    },
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                            ValueName = "SubscribedContent-338389Enabled",
                            RecommendedValue = 0,
                            EnabledValue = [1],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-system-pane-suggestions",
                    Name = "Show suggestions in Notification Center",
                    Description = "Display helpful suggestions in the Action Center and Notification Center",
                    GroupName = "Additional Settings",
                    Icon = "MessageBadge",
                    InputType = InputType.Toggle,
                    Dependencies = new List<SettingDependency>
                    {
                        new SettingDependency
                        {
                            DependencyType = SettingDependencyType.RequiresValueBeforeAnyChange,
                            DependentSettingId = "notifications-system-pane-suggestions",
                            RequiredSettingId = "privacy-ads-promotional-master",
                            RequiredModule = "PrivacyOptimizations",
                            RequiredValue = "Custom",
                        },
                    },
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",
                            ValueName = "SystemPaneSuggestionsEnabled",
                            RecommendedValue = 0,
                            EnabledValue = [1],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-banner-duration",
                    IsSubjectivePreference = true,
                    Name = "Notification Banner Duration",
                    Description = "Controls how long notification banners stay visible on screen before dismissing (in seconds)",
                    GroupName = "System Notifications",
                    Icon = "AlertUrgent",
                    IconPack = "Fluent",
                    InputType = InputType.Selection,
                    IsWindows11Only = true,
                    MinimumBuildNumber = 26300,
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Control Panel\Accessibility",
                            ValueName = "MessageDuration",
                            RecommendedValue = null,
                            DefaultValue = 5,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                    ComboBox = new ComboBoxMetadata
                    {
                        Options = new[]
                        {
                            new ComboBoxOption
                            {
                                DisplayName = "5 seconds (Default)",
                                ValueMappings = new Dictionary<string, object?> { ["MessageDuration"] = 5 },
                                IsDefault = true,
                            },
                            new ComboBoxOption
                            {
                                DisplayName = "7 seconds",
                                ValueMappings = new Dictionary<string, object?> { ["MessageDuration"] = 7 },
                            },
                            new ComboBoxOption
                            {
                                DisplayName = "15 seconds",
                                ValueMappings = new Dictionary<string, object?> { ["MessageDuration"] = 15 },
                            },
                            new ComboBoxOption
                            {
                                DisplayName = "30 seconds",
                                ValueMappings = new Dictionary<string, object?> { ["MessageDuration"] = 30 },
                            },
                            new ComboBoxOption
                            {
                                DisplayName = "1 minute",
                                ValueMappings = new Dictionary<string, object?> { ["MessageDuration"] = 60 },
                            },
                            new ComboBoxOption
                            {
                                DisplayName = "5 minutes",
                                ValueMappings = new Dictionary<string, object?> { ["MessageDuration"] = 300 },
                            },
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-usb-errors",
                    RecommendedToggleState = false,
                    Name = "USB Connection Error Notifications",
                    Description = "Show notifications when a USB device malfunctions, fails to enumerate, or exceeds hub power limits",
                    GroupName = "System Notifications",
                    InputType = InputType.Toggle,
                    Icon = "Usb",
                    IconPack = "Fluent",
                    IsSubjectivePreference = true,
                    MinimumBuildNumber = 26300,
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Shell\USB",
                            ValueName = "NotifyOnUsbErrors",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = null,
                            ValueType = RegistryValueKind.DWord,
                            IsGroupPolicy = false,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-capability-access",
                    Name = "Capability Access Notifications",
                    Description = "Show notifications when apps request access to system capabilities and permissions",
                    GroupName = "System Notifications",
                    Icon = "LockOpenAlertOutline",
                    InputType = InputType.Toggle,
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings\Windows.SystemToast.CapabilityAccess",
                            ValueName = "Enabled",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-startup-app",
                    Name = "Startup App Notifications",
                    Description = "Show notifications when apps are added to your Windows startup list",
                    GroupName = "System Notifications",
                    Icon = "ArchiveAlert",
                    InputType = InputType.Toggle,
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings\Windows.SystemToast.StartupApp",
                            ValueName = "Enabled",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-app-location-request",
                    Name = "Notify when apps request location",
                    Description = "Show notifications when apps attempt to access your location information",
                    GroupName = "Privacy Notifications",
                    Icon = "MapMarker",
                    InputType = InputType.Toggle,
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location",
                            ValueName = "ShowGlobalPrompts",
                            RecommendedValue = 1,
                            EnabledValue = [1],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-clock-change",
                    Name = "Clock Change Notifications",
                    Description = "Show notifications when daylight saving time changes occur",
                    GroupName = "System Notifications",
                    Icon = "ClockAlertOutline",
                    InputType = InputType.Toggle,
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Control Panel\Desktop",
                            ValueName = "DstNotification",
                            RecommendedValue = 0,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-windows-security",
                    Name = "Windows Security Notifications",
                    Description = "Show all notifications from Windows Security about threats, scans, and protection status",
                    GroupName = "Security Notifications",
                    IconPack = "Fluent",
                    Icon = "ShieldError",
                    InputType = InputType.Toggle,
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_LOCAL_MACHINE\Software\Microsoft\Windows Defender Security Center\Notifications",
                            ValueName = "DisableNotifications",
                            RecommendedValue = 0,
                            EnabledValue = [0, null],
                            DisabledValue = [1],
                            DefaultValue = null,
                            ValueType = RegistryValueKind.DWord,
                        },
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows Defender Security Center\Notifications",
                            ValueName = "DisableNotifications",
                            RecommendedValue = 0,
                            EnabledValue = [0, null],
                            DisabledValue = [1],
                            DefaultValue = null,
                            ValueType = RegistryValueKind.DWord,
                            IsGroupPolicy = true,
                        },
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows Defender Security Center\Notifications",
                            ValueName = "DisableNotifications",
                            RecommendedValue = 0,
                            EnabledValue = [0, null],
                            DisabledValue = [1],
                            DefaultValue = null,
                            ValueType = RegistryValueKind.DWord,
                            IsGroupPolicy = true,
                        },
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows Defender Security Center\Notifications",
                            ValueName = "DisableEnhancedNotifications",
                            RecommendedValue = 0,
                            EnabledValue = [0, null],
                            DisabledValue = [1],
                            DefaultValue = null,
                            ValueType = RegistryValueKind.DWord,
                            IsGroupPolicy = true,
                        },
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_LOCAL_MACHINE\Software\Policies\Microsoft\Windows Defender Security Center\Notifications",
                            ValueName = "DisableEnhancedNotifications",
                            RecommendedValue = 0,
                            EnabledValue = [0, null],
                            DisabledValue = [1],
                            DefaultValue = null,
                            ValueType = RegistryValueKind.DWord,
                            IsGroupPolicy = true,
                        },
                    },
                },
                new SettingDefinition
                {
                    Id = "notifications-security-maintenance",
                    Name = "Security and Maintenance Notifications",
                    Description = "Show notifications from the Security and Maintenance Action Center",
                    GroupName = "Security Notifications",
                    Icon = "ShieldSync",
                    InputType = InputType.Toggle,
                    RegistrySettings = new List<RegistrySetting>
                    {
                        new RegistrySetting
                        {
                            KeyPath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings\Windows.SystemToast.SecurityAndMaintenance",
                            ValueName = "Enabled",
                            RecommendedValue = 1,
                            EnabledValue = [1, null],
                            DisabledValue = [0],
                            DefaultValue = 1,
                            ValueType = RegistryValueKind.DWord,
                        },
                    },
                },
            },
        };
    }
}
