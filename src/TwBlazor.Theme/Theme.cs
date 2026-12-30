using System.Reflection.Metadata;
using TwBlazor.Configuration;
using TwBlazor.Configuration.Color;
using TwBlazor.Configuration.Components;
using TwBlazor.Enums;

[assembly: MetadataUpdateHandler(typeof(TwBlazor.Theme.ThemeUpdateHandler))]

namespace TwBlazor.Theme;

public static class Theme
{
    #region CodeExample GetStartedTheme
    public static TwBlazorTheme CreateDefaultTheme()
    {
        #region utility classes

        var flexbox = new TwBlazorFlexbox
        {
            Row = "flex-row",
            RowReverse = "flex-row-reverse",
            Col = "flex-col",
            ColReverse = "flex-col-reverse",
            Wrap = "flex-wrap",
            NoWrap = "flex-nowrap",
            WrapReverse = "flex-wrap-reverse",
            Grow = "grow",
            GrowNone = "grow-0",
            Shrink = "shrink",
            ShrinkNone = "shrink-0",
            Flex1 = "flex-1",
            Justify = new()
            {
                Start = "justify-start",
                Center = "justify-center",
                End = "justify-end",
                Between = "justify-between",
                Around = "justify-around",
                Evenly = "justify-evenly",
                Stretch = "justify-stretch"
            },
            Align = new()
            {
                Start = "items-start",
                Center = "items-center",
                End = "items-end",
                Stretch = "items-stretch",
                Baseline = "items-baseline"
            },
            AlignContent = new()
            {
                Start = "content-start",
                Center = "content-center",
                End = "content-end",
                Between = "content-between",
                Around = "content-around",
                Evenly = "content-evenly",
                Stretch = "content-stretch"
            },
            AlignSelf = new()
            {
                Start = "self-start",
                Center = "self-center",
                End = "self-end",
                Stretch = "self-stretch",
                Baseline = "self-baseline"
            },
            ResponsiveDirection = new()
            {
                Row = new("flex-row", "sm:flex-row", "md:flex-row", "lg:flex-row", "xl:flex-row", "2xl:flex-row"),
                RowReverse = new("flex-row-reverse", "sm:flex-row-reverse", "md:flex-row-reverse", "lg:flex-row-reverse", "xl:flex-row-reverse", "2xl:flex-row-reverse"),
                Col = new("flex-col", "sm:flex-col", "md:flex-col", "lg:flex-col", "xl:flex-col", "2xl:flex-col"),
                ColReverse = new("flex-col-reverse", "sm:flex-col-reverse", "md:flex-col-reverse", "lg:flex-col-reverse", "xl:flex-col-reverse", "2xl:flex-col-reverse")
            },
            Basis = new()
            {
                Auto = "basis-auto",
                Full = "basis-full",
                Half = "basis-1/2",
                Third = "basis-1/3",
                TwoThirds = "basis-2/3",
                Quarter = "basis-1/4",
                ThreeQuarters = "basis-3/4"
            },
            FlexAuto = "flex-auto",
            FlexInitial = "flex-initial",
            FlexNone = "flex-none",
            Order = new() { [1] = "order-1", [2] = "order-2", [3] = "order-3", [4] = "order-4", [5] = "order-5", [6] = "order-6", [7] = "order-7", [8] = "order-8", [9] = "order-9", [10] = "order-10", [11] = "order-11", [12] = "order-12" },
            OrderFirst = "order-first",
            OrderLast = "order-last"
        };

        var anchor = new TwAnchorPosition
        {
            Center = $"{flexbox.Align.Center} {flexbox.Justify.Center}",
            CenterLeft = $"{flexbox.Align.Center} {flexbox.Justify.Start}",
            CenterRight = $"{flexbox.Align.Center} {flexbox.Justify.End}",
            TopCenter = $"{flexbox.Align.Start} {flexbox.Justify.Center}",
            TopLeft = $"{flexbox.Align.Start} {flexbox.Justify.Start}",
            TopRight = $"{flexbox.Align.Start} {flexbox.Justify.End}",
            BottomCenter = $"{flexbox.Align.End} {flexbox.Justify.Center}",
            BottomLeft = $"{flexbox.Align.End} {flexbox.Justify.Start}",
            BottomRight = $"{flexbox.Align.End} {flexbox.Justify.End}",
        };

        var text = new TwTextColor
        {
            Light =
            {
                Primary = "text-purple-200",
                Accent = "text-fuchsia-200",
                Success = "text-green-200",
                Danger = "text-red-200",
                Warning = "text-yellow-200",
                Info = "text-blue-200",
                Light = "text-white",
                Dark = "text-gray-200"
            },
            Medium =
            {
                Primary = "text-purple-600",
                Accent = "text-fuchsia-700",
                Success = "text-green-800",
                Danger = "text-red-700",
                Warning = "text-yellow-800",
                Info = "text-blue-600",
                Light = "text-gray-100",
                Dark = "text-gray-950",
            },
            Dark =
            {
                Primary = "text-purple-900",
                Accent = "text-fuchsia-900",
                Success = "text-green-900",
                Danger = "text-red-900",
                Warning = "text-yellow-900",
                Info = "text-blue-900",
                Light = "text-gray-300",
                Dark = "text-gray-900"
            }
        };

        var darkText = new TwTextColor
        {
            Light =
            {
                Primary = "dark:text-purple-200",
                Accent = "dark:text-fuchsia-200",
                Success = "dark:text-green-200",
                Danger = "dark:text-red-200",
                Warning = "dark:text-yellow-200",
                Info = "dark:text-blue-200",
                Dark = "dark:text-gray-200"
            },
            Medium =
            {
                Primary = "dark:text-purple-600",
                Accent = "dark:text-fuchsia-600",
                Success = "dark:text-green-600",
                Danger = "dark:text-red-600",
                Warning = "dark:text-yellow-600",
                Info = "dark:text-blue-600",
                Light = "dark:text-white",
                Dark = "dark:text-gray-950",
            },
            Dark =
            {
                Primary = "dark:text-purple-900",
                Accent = "dark:text-fuchsia-900",
                Success = "dark:text-green-900",
                Danger = "dark:text-red-900",
                Warning = "dark:text-yellow-900",
                Info = "dark:text-blue-900",
                Dark = "dark:text-gray-900"
            }
        };

        var borderColors = new TwBlazorPalette
        {
            Primary = "border-purple-600 dark:border-purple-500",
            Accent = "border-fuchsia-600 dark:border-fuchsia-400",
            Success = "border-green-600 dark:border-green-400",
            Danger = "border-red-600 dark:border-red-400",
            Warning = "border-yellow-700 dark:border-yellow-400",
            Info = "border-blue-600 dark:border-blue-400",
            Light = "border-gray-100 dark:border-gray-200",
            Dark = "border-gray-900 dark:border-gray-700"
        };

        var hoverColors = new TwBlazorPalette
        {
            Primary = "hover:bg-purple-50 dark:hover:bg-purple-900/20",
            Accent = "hover:bg-fuchsia-50 dark:hover:bg-fuchsia-900/20",
            Success = "hover:bg-green-50 dark:hover:bg-green-900/20",
            Danger = "hover:bg-red-50 dark:hover:bg-red-900/20",
            Warning = "hover:bg-yellow-50 dark:hover:bg-yellow-900/20",
            Info = "hover:bg-blue-50 dark:hover:bg-blue-900/20",
            Light = "hover:bg-gray-100/10",
            Dark = "hover:bg-gray-900/10 dark:hover:bg-white/10"
        };

        var background = new TwBackgroundColor
        {
            Lightest = new()
            {
                Primary = $"bg-purple-50",
                Accent = $"bg-fuchsia-50",
                Success = $"bg-green-50",
                Danger = $"bg-red-50",
                Warning = $"bg-yellow-50",
                Info = $"bg-blue-50",
                Light = $"bg-white",
                Dark = $"bg-gray-50"
            },
            Light = new()
            {
                Primary = $"bg-purple-200",
                Accent = $"bg-fuchsia-200",
                Success = $"bg-green-200",
                Danger = $"bg-red-200",
                Warning = $"bg-yellow-200",
                Info = $"bg-blue-200",
                Light = $"bg-white",
                Dark = $"bg-gray-200"
            },
            Medium = new()
            {
                Primary = $"bg-purple-600",
                Accent = $"bg-fuchsia-600",
                Success = $"bg-green-700",
                Danger = $"bg-red-600",
                Warning = $"bg-yellow-600",
                Info = $"bg-blue-600",
                Light = $"bg-gray-100",
                Dark = $"bg-gray-600",
            },
            Dark = new()
            {
                Primary = $"bg-purple-900",
                Accent = $"bg-fuchsia-900",
                Success = $"bg-green-900",
                Danger = $"bg-red-900",
                Warning = $"bg-yellow-900",
                Info = $"bg-blue-900",
                Light = $"bg-gray-300",
                Dark = $"bg-gray-900"
            },
            Darkest = new()
            {
                Primary = $"bg-purple-950",
                Accent = $"bg-fuchsia-950",
                Success = $"bg-green-950",
                Danger = $"bg-red-950",
                Warning = $"bg-yellow-950",
                Info = $"bg-blue-950",
                Light = $"bg-gray-950",
                Dark = $"bg-black"
            }
        };

        var darkBackground = new TwBackgroundColor
        {
            Lightest = new()
            {
                Primary = $"dark:bg-purple-50",
                Accent = $"dark:bg-fuchsia-50",
                Success = $"dark:bg-green-50",
                Danger = $"dark:bg-red-50",
                Warning = $"dark:bg-yellow-50",
                Info = $"dark:bg-blue-50",
                Dark = $"dark:bg-gray-50"
            },
            Light = new()
            {
                Primary = $"dark:bg-purple-200",
                Accent = $"dark:bg-fuchsia-200",
                Success = $"dark:bg-green-200",
                Danger = $"dark:bg-red-200",
                Warning = $"dark:bg-yellow-200",
                Info = $"dark:bg-blue-200",
                Dark = $"dark:bg-gray-200",
            },
            Medium = new()
            {
                Primary = $"dark:bg-purple-600",
                Accent = $"dark:bg-fuchsia-600",
                Success = $"dark:bg-green-600",
                Danger = $"dark:bg-red-600",
                Warning = $"dark:bg-yellow-600",
                Info = $"dark:bg-blue-600",
                Light = $"dark:bg-white",
                Dark = $"dark:bg-gray-600",
            },
            Dark = new()
            {
                Primary = $"dark:bg-purple-900",
                Accent = $"dark:bg-fuchsia-900",
                Success = $"dark:bg-green-900",
                Danger = $"dark:bg-red-900",
                Warning = $"dark:bg-yellow-900",
                Info = $"dark:bg-blue-900",
                Dark = $"dark:bg-gray-900",
            },
            Darkest = new()
            {
                Primary = $"dark:bg-purple-950",
                Accent = $"dark:bg-fuchsia-950",
                Success = $"dark:bg-green-950",
                Danger = $"dark:bg-red-950",
                Warning = $"dark:bg-yellow-950",
                Info = $"dark:bg-blue-950",
                Dark = $"dark:bg-black",
            }
        };

        var checkBoxRadioButtonColors = new TwBlazorPalette()
        {
            Primary = "checked:bg-purple-600 checked:border-purple-600 dark:checked:bg-purple-500 dark:checked:border-purple-500",
            Accent = "checked:bg-fuchsia-600 checked:border-fuchsia-600 dark:checked:bg-fuchsia-500 dark:checked:border-fuchsia-500",
            Success = "checked:bg-green-600 checked:border-green-600 dark:checked:bg-green-500 dark:checked:border-green-500",
            Danger = "checked:bg-red-600 checked:border-red-600 dark:checked:bg-red-500 dark:checked:border-red-500",
            Warning = "checked:bg-yellow-700 checked:border-yellow-700 dark:checked:bg-yellow-500 dark:checked:border-yellow-500",
            Info = "checked:bg-blue-600 checked:border-blue-600 dark:checked:bg-blue-500 dark:checked:border-blue-500",
            Light = "checked:bg-white checked:border-gray-900 dark:checked:bg-white dark:checked:border-gray-500",
            Dark = "checked:bg-gray-900 checked:border-gray-900 dark:checked:bg-gray-900 dark:checked:border-gray-900"
        };

        var neutralSurface = new TwSurfacePalette
        {
            Background = "bg-[oklch(100%_0_0)] dark:bg-[oklch(28%_0.016_252.42)]",
            Body = "bg-[oklch(98.5%_0_0)] dark:bg-[oklch(20%_0.015_253)]",
            BackgroundSubtle = "bg-[oklch(98%_0_0)] dark:bg-[oklch(24.5%_0.014_253.1)]",
            Border = "border-[oklch(92%_0_0)] dark:border-[oklch(40%_0.012_254.09)]",
            BorderSubtle = "border-[oklch(98%_0_0)] dark:border-[oklch(33%_0.014_253.1)]",
            Hover = "hover:bg-[oklch(98%_0_0)] dark:hover:bg-[oklch(23.26%_0.014_253.1)]",
            Elevated = "bg-[oklch(97%_0_0)] dark:bg-[oklch(34%_0.018_253)]",
            Overlay = "bg-[oklch(100%_0_0)] dark:bg-[oklch(40%_0.016_253)]",
            BorderStrong = "border-[oklch(21%_0.006_285.885)]/50 dark:border-[oklch(97.807%_0.029_256.847)]/45"
        };

        var neutralText = new TwNeutralTextPalette
        {
            Heading = "text-[oklch(21%_0.006_285.885)] dark:text-[oklch(97.807%_0.029_256.847)]",
            Secondary = "text-[oklch(40%_0.006_285.885)] dark:text-[oklch(88%_0.02_256.847)]",
            Muted = "text-[oklch(50%_0.006_285.885)] dark:text-[oklch(78%_0.02_256.847)]",
            Subtle = "text-[oklch(55%_0.006_285.885)] dark:text-[oklch(68%_0.02_256.847)]"
        };

        var tokens = new TwBlazorTokens
        {
            InputHeight = "h-10",
            InputDenseHeight = "h-8",
            InputLabelText = $"text-xs font-normal tracking-wide {neutralText.Muted}",
            FocusRing = "focus-visible:ring-2 focus-visible:ring-purple-500 dark:focus-visible:ring-purple-400",
            FocusRingInset = "focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-purple-500 dark:focus-visible:ring-purple-400",
            FocusRingCurrent = "focus-visible:ring-2 focus-visible:ring-current",
            FocusRingOffset = "focus-visible:ring-offset-[oklch(100%_0_0)] dark:focus-visible:ring-offset-[oklch(28%_0.016_252.42)]",
            Transparent = "bg-transparent",
            Track = "bg-[oklch(95%_0_0)] dark:bg-[oklch(21.15%_0.012_254.09)]",
            TrackStrong = "bg-[oklch(91%_0_0)] dark:bg-[oklch(32%_0.016_253)]",
            Placeholder = "bg-[oklch(89%_0_0)] dark:bg-[oklch(40%_0.016_253)]",
            RaisedSurface = "bg-white dark:bg-[oklch(34%_0.018_253)]",
            SurfaceRing = "ring-[oklch(100%_0_0)] dark:ring-[oklch(28%_0.016_252.42)]",
            HoverText = "hover:text-[oklch(21%_0.006_285.885)] dark:hover:text-[oklch(97.807%_0.029_256.847)]",
            HoverFill = "hover:bg-[oklch(21%_0.006_285.885)]/10 dark:hover:bg-[oklch(97.807%_0.029_256.847)]/10",
            RowHover = "hover:bg-[oklch(21%_0.006_285.885)]/5 dark:hover:bg-[oklch(97.807%_0.029_256.847)]/8",
            HoverBorder = "hover:border-[oklch(21%_0.006_285.885)]/40 dark:hover:border-[oklch(97.807%_0.029_256.847)]/40",
            HoverBorderStrong = "hover:border-[oklch(21%_0.006_285.885)]/45 dark:hover:border-[oklch(97.807%_0.029_256.847)]/45",
            HairlineRing = "ring-1 ring-inset ring-[oklch(21%_0.006_285.885)]/10 dark:ring-[oklch(97.807%_0.029_256.847)]/15",
            DisabledInk = "text-[oklch(21%_0.006_285.885)]/40 dark:text-[oklch(97.807%_0.029_256.847)]/40",
            AriaDisabledInk = "aria-disabled:text-[oklch(21%_0.006_285.885)]/40 dark:aria-disabled:text-[oklch(97.807%_0.029_256.847)]/40",
            DisabledControl = "disabled:opacity-40 disabled:cursor-not-allowed disabled:hover:bg-transparent forced-colors:text-[ButtonText] forced-colors:disabled:text-[GrayText]",
            Backdrop = "bg-black/50",
            ListReset = "list-none m-0 p-0",
            ReduceMotion = "motion-reduce:transition-none"
        };

        var display = new TwBlazorDisplay
        {
            Block = "block",
            InlineBlock = "inline-block",
            Flex = "flex",
            InlineFlex = "inline-flex",
            Grid = "grid",
            InlineGrid = "inline-grid",
            Hidden = "hidden",
            Contents = "contents",
            ScreenReaderOnly = "sr-only"
        };

        var spacing = new TwBlazorSpacing
        {
            Gap = new()
            {
                [0] = "gap-0",
                [0.5] = "gap-0.5",
                [1] = "gap-1",
                [1.5] = "gap-1.5",
                [2] = "gap-2",
                [2.5] = "gap-2.5",
                [3] = "gap-3",
                [3.5] = "gap-3.5",
                [4] = "gap-4",
                [5] = "gap-5",
                [6] = "gap-6",
                [7] = "gap-7",
                [8] = "gap-8",
                [10] = "gap-10",
                [12] = "gap-12",
                [14] = "gap-14",
                [16] = "gap-16",
                [20] = "gap-20",
                [24] = "gap-24"
            },
            GapX = new()
            {
                [0] = "gap-x-0",
                [0.5] = "gap-x-0.5",
                [1] = "gap-x-1",
                [1.5] = "gap-x-1.5",
                [2] = "gap-x-2",
                [2.5] = "gap-x-2.5",
                [3] = "gap-x-3",
                [3.5] = "gap-x-3.5",
                [4] = "gap-x-4",
                [5] = "gap-x-5",
                [6] = "gap-x-6",
                [7] = "gap-x-7",
                [8] = "gap-x-8",
                [10] = "gap-x-10",
                [12] = "gap-x-12",
                [14] = "gap-x-14",
                [16] = "gap-x-16",
                [20] = "gap-x-20",
                [24] = "gap-x-24"
            },
            GapY = new()
            {
                [0] = "gap-y-0",
                [0.5] = "gap-y-0.5",
                [1] = "gap-y-1",
                [1.5] = "gap-y-1.5",
                [2] = "gap-y-2",
                [2.5] = "gap-y-2.5",
                [3] = "gap-y-3",
                [3.5] = "gap-y-3.5",
                [4] = "gap-y-4",
                [5] = "gap-y-5",
                [6] = "gap-y-6",
                [7] = "gap-y-7",
                [8] = "gap-y-8",
                [10] = "gap-y-10",
                [12] = "gap-y-12",
                [14] = "gap-y-14",
                [16] = "gap-y-16",
                [20] = "gap-y-20",
                [24] = "gap-y-24"
            },
            Padding = new()
            {
                [0] = "p-0",
                [0.5] = "p-0.5",
                [1] = "p-1",
                [1.5] = "p-1.5",
                [2] = "p-2",
                [2.5] = "p-2.5",
                [3] = "p-3",
                [3.5] = "p-3.5",
                [4] = "p-4",
                [5] = "p-5",
                [6] = "p-6",
                [7] = "p-7",
                [8] = "p-8",
                [10] = "p-10",
                [12] = "p-12",
                [14] = "p-14",
                [16] = "p-16",
                [20] = "p-20",
                [24] = "p-24"
            },
            PaddingX = new()
            {
                [0] = "px-0",
                [0.5] = "px-0.5",
                [1] = "px-1",
                [1.5] = "px-1.5",
                [2] = "px-2",
                [2.5] = "px-2.5",
                [3] = "px-3",
                [3.5] = "px-3.5",
                [4] = "px-4",
                [5] = "px-5",
                [6] = "px-6",
                [7] = "px-7",
                [8] = "px-8",
                [10] = "px-10",
                [12] = "px-12",
                [14] = "px-14",
                [16] = "px-16",
                [20] = "px-20",
                [24] = "px-24"
            },
            PaddingY = new()
            {
                [0] = "py-0",
                [0.5] = "py-0.5",
                [1] = "py-1",
                [1.5] = "py-1.5",
                [2] = "py-2",
                [2.5] = "py-2.5",
                [3] = "py-3",
                [3.5] = "py-3.5",
                [4] = "py-4",
                [5] = "py-5",
                [6] = "py-6",
                [7] = "py-7",
                [8] = "py-8",
                [10] = "py-10",
                [12] = "py-12",
                [14] = "py-14",
                [16] = "py-16",
                [20] = "py-20",
                [24] = "py-24"
            },
            PaddingTop = new()
            {
                [0] = "pt-0",
                [0.5] = "pt-0.5",
                [1] = "pt-1",
                [1.5] = "pt-1.5",
                [2] = "pt-2",
                [2.5] = "pt-2.5",
                [3] = "pt-3",
                [3.5] = "pt-3.5",
                [4] = "pt-4",
                [5] = "pt-5",
                [6] = "pt-6",
                [7] = "pt-7",
                [8] = "pt-8",
                [10] = "pt-10",
                [12] = "pt-12",
                [14] = "pt-14",
                [16] = "pt-16",
                [20] = "pt-20",
                [24] = "pt-24"
            },
            PaddingBottom = new()
            {
                [0] = "pb-0",
                [0.5] = "pb-0.5",
                [1] = "pb-1",
                [1.5] = "pb-1.5",
                [2] = "pb-2",
                [2.5] = "pb-2.5",
                [3] = "pb-3",
                [3.5] = "pb-3.5",
                [4] = "pb-4",
                [5] = "pb-5",
                [6] = "pb-6",
                [7] = "pb-7",
                [8] = "pb-8",
                [10] = "pb-10",
                [12] = "pb-12",
                [14] = "pb-14",
                [16] = "pb-16",
                [20] = "pb-20",
                [24] = "pb-24"
            },
            PaddingStart = new()
            {
                [0] = "ps-0",
                [0.5] = "ps-0.5",
                [1] = "ps-1",
                [1.5] = "ps-1.5",
                [2] = "ps-2",
                [2.5] = "ps-2.5",
                [3] = "ps-3",
                [3.5] = "ps-3.5",
                [4] = "ps-4",
                [5] = "ps-5",
                [6] = "ps-6",
                [7] = "ps-7",
                [8] = "ps-8",
                [10] = "ps-10",
                [12] = "ps-12",
                [14] = "ps-14",
                [16] = "ps-16",
                [20] = "ps-20",
                [24] = "ps-24"
            },
            Margin = new()
            {
                [0] = "m-0",
                [0.5] = "m-0.5",
                [1] = "m-1",
                [1.5] = "m-1.5",
                [2] = "m-2",
                [2.5] = "m-2.5",
                [3] = "m-3",
                [3.5] = "m-3.5",
                [4] = "m-4",
                [5] = "m-5",
                [6] = "m-6",
                [7] = "m-7",
                [8] = "m-8",
                [10] = "m-10",
                [12] = "m-12",
                [14] = "m-14",
                [16] = "m-16",
                [20] = "m-20",
                [24] = "m-24"
            },
            MarginTop = new()
            {
                [0] = "mt-0",
                [0.5] = "mt-0.5",
                [1] = "mt-1",
                [1.5] = "mt-1.5",
                [2] = "mt-2",
                [2.5] = "mt-2.5",
                [3] = "mt-3",
                [3.5] = "mt-3.5",
                [4] = "mt-4",
                [5] = "mt-5",
                [6] = "mt-6",
                [7] = "mt-7",
                [8] = "mt-8",
                [10] = "mt-10",
                [12] = "mt-12",
                [14] = "mt-14",
                [16] = "mt-16",
                [20] = "mt-20",
                [24] = "mt-24"
            },
            MarginBottom = new()
            {
                [0] = "mb-0",
                [0.5] = "mb-0.5",
                [1] = "mb-1",
                [1.5] = "mb-1.5",
                [2] = "mb-2",
                [2.5] = "mb-2.5",
                [3] = "mb-3",
                [3.5] = "mb-3.5",
                [4] = "mb-4",
                [5] = "mb-5",
                [6] = "mb-6",
                [7] = "mb-7",
                [8] = "mb-8",
                [10] = "mb-10",
                [12] = "mb-12",
                [14] = "mb-14",
                [16] = "mb-16",
                [20] = "mb-20",
                [24] = "mb-24"
            },
            MarginStart = new()
            {
                [0] = "ms-0",
                [0.5] = "ms-0.5",
                [1] = "ms-1",
                [1.5] = "ms-1.5",
                [2] = "ms-2",
                [2.5] = "ms-2.5",
                [3] = "ms-3",
                [3.5] = "ms-3.5",
                [4] = "ms-4",
                [5] = "ms-5",
                [6] = "ms-6",
                [7] = "ms-7",
                [8] = "ms-8",
                [10] = "ms-10",
                [12] = "ms-12",
                [14] = "ms-14",
                [16] = "ms-16",
                [20] = "ms-20",
                [24] = "ms-24"
            },
            MarginEnd = new()
            {
                [0] = "me-0",
                [0.5] = "me-0.5",
                [1] = "me-1",
                [1.5] = "me-1.5",
                [2] = "me-2",
                [2.5] = "me-2.5",
                [3] = "me-3",
                [3.5] = "me-3.5",
                [4] = "me-4",
                [5] = "me-5",
                [6] = "me-6",
                [7] = "me-7",
                [8] = "me-8",
                [10] = "me-10",
                [12] = "me-12",
                [14] = "me-14",
                [16] = "me-16",
                [20] = "me-20",
                [24] = "me-24"
            },
            InteractiveRowPadding = "px-4 py-3",
            PushEnd = "ms-auto",
            PushBottom = "mt-auto"
        };

        var interaction = new TwBlazorInteraction
        {
            DisabledOpacity = "opacity-40",
            PointerCursor = "cursor-pointer",
            DisabledCursor = "cursor-not-allowed",
            ReadonlyCursor = "cursor-default",
            PointerEventsNone = "pointer-events-none",
            FocusOutlineNone = "focus:outline-hidden"
        };

        var sizing = new TwBlazorSizing
        {

            FullWidth = "w-full",
            FullHeight = "h-full",
            Full = "w-full h-full",
            MinWidthNone = "min-w-0",
            Icon = new()
            {
                Xs = "size-3",
                Sm = "size-4",
                Md = "size-5",
                Lg = "size-6",
                Xl = "size-8"
            },
            MaxWidth = new()
            {
                Xs = "max-w-xs",
                Sm = "max-w-sm",
                Md = "max-w-md",
                Lg = "max-w-lg",
                Xl = "max-w-xl",
                Xl2 = "max-w-2xl",
                Xl3 = "max-w-3xl",
                Xl4 = "max-w-4xl",
                Xl5 = "max-w-5xl",
                Xl6 = "max-w-6xl",
                Xl7 = "max-w-7xl",
                Prose = "max-w-prose",
                Full = "max-w-full",
                None = "max-w-none"
            }
        };

        // Tailwind only compiles class names written out in full, so every breakpoint's class is listed here.
        var grid = new TwBlazorGrid
        {
            Cols = new()
            {
                [1] = new("grid-cols-1", "sm:grid-cols-1", "md:grid-cols-1", "lg:grid-cols-1", "xl:grid-cols-1", "2xl:grid-cols-1"),
                [2] = new("grid-cols-2", "sm:grid-cols-2", "md:grid-cols-2", "lg:grid-cols-2", "xl:grid-cols-2", "2xl:grid-cols-2"),
                [3] = new("grid-cols-3", "sm:grid-cols-3", "md:grid-cols-3", "lg:grid-cols-3", "xl:grid-cols-3", "2xl:grid-cols-3"),
                [4] = new("grid-cols-4", "sm:grid-cols-4", "md:grid-cols-4", "lg:grid-cols-4", "xl:grid-cols-4", "2xl:grid-cols-4"),
                [5] = new("grid-cols-5", "sm:grid-cols-5", "md:grid-cols-5", "lg:grid-cols-5", "xl:grid-cols-5", "2xl:grid-cols-5"),
                [6] = new("grid-cols-6", "sm:grid-cols-6", "md:grid-cols-6", "lg:grid-cols-6", "xl:grid-cols-6", "2xl:grid-cols-6"),
                [7] = new("grid-cols-7", "sm:grid-cols-7", "md:grid-cols-7", "lg:grid-cols-7", "xl:grid-cols-7", "2xl:grid-cols-7"),
                [8] = new("grid-cols-8", "sm:grid-cols-8", "md:grid-cols-8", "lg:grid-cols-8", "xl:grid-cols-8", "2xl:grid-cols-8"),
                [9] = new("grid-cols-9", "sm:grid-cols-9", "md:grid-cols-9", "lg:grid-cols-9", "xl:grid-cols-9", "2xl:grid-cols-9"),
                [10] = new("grid-cols-10", "sm:grid-cols-10", "md:grid-cols-10", "lg:grid-cols-10", "xl:grid-cols-10", "2xl:grid-cols-10"),
                [11] = new("grid-cols-11", "sm:grid-cols-11", "md:grid-cols-11", "lg:grid-cols-11", "xl:grid-cols-11", "2xl:grid-cols-11"),
                [12] = new("grid-cols-12", "sm:grid-cols-12", "md:grid-cols-12", "lg:grid-cols-12", "xl:grid-cols-12", "2xl:grid-cols-12")
            },
            Rows = new()
            {
                [1] = new("grid-rows-1", "sm:grid-rows-1", "md:grid-rows-1", "lg:grid-rows-1", "xl:grid-rows-1", "2xl:grid-rows-1"),
                [2] = new("grid-rows-2", "sm:grid-rows-2", "md:grid-rows-2", "lg:grid-rows-2", "xl:grid-rows-2", "2xl:grid-rows-2"),
                [3] = new("grid-rows-3", "sm:grid-rows-3", "md:grid-rows-3", "lg:grid-rows-3", "xl:grid-rows-3", "2xl:grid-rows-3"),
                [4] = new("grid-rows-4", "sm:grid-rows-4", "md:grid-rows-4", "lg:grid-rows-4", "xl:grid-rows-4", "2xl:grid-rows-4"),
                [5] = new("grid-rows-5", "sm:grid-rows-5", "md:grid-rows-5", "lg:grid-rows-5", "xl:grid-rows-5", "2xl:grid-rows-5"),
                [6] = new("grid-rows-6", "sm:grid-rows-6", "md:grid-rows-6", "lg:grid-rows-6", "xl:grid-rows-6", "2xl:grid-rows-6")
            },
            ColSpan = new()
            {
                [1] = new("col-span-1", "sm:col-span-1", "md:col-span-1", "lg:col-span-1", "xl:col-span-1", "2xl:col-span-1"),
                [2] = new("col-span-2", "sm:col-span-2", "md:col-span-2", "lg:col-span-2", "xl:col-span-2", "2xl:col-span-2"),
                [3] = new("col-span-3", "sm:col-span-3", "md:col-span-3", "lg:col-span-3", "xl:col-span-3", "2xl:col-span-3"),
                [4] = new("col-span-4", "sm:col-span-4", "md:col-span-4", "lg:col-span-4", "xl:col-span-4", "2xl:col-span-4"),
                [5] = new("col-span-5", "sm:col-span-5", "md:col-span-5", "lg:col-span-5", "xl:col-span-5", "2xl:col-span-5"),
                [6] = new("col-span-6", "sm:col-span-6", "md:col-span-6", "lg:col-span-6", "xl:col-span-6", "2xl:col-span-6"),
                [7] = new("col-span-7", "sm:col-span-7", "md:col-span-7", "lg:col-span-7", "xl:col-span-7", "2xl:col-span-7"),
                [8] = new("col-span-8", "sm:col-span-8", "md:col-span-8", "lg:col-span-8", "xl:col-span-8", "2xl:col-span-8"),
                [9] = new("col-span-9", "sm:col-span-9", "md:col-span-9", "lg:col-span-9", "xl:col-span-9", "2xl:col-span-9"),
                [10] = new("col-span-10", "sm:col-span-10", "md:col-span-10", "lg:col-span-10", "xl:col-span-10", "2xl:col-span-10"),
                [11] = new("col-span-11", "sm:col-span-11", "md:col-span-11", "lg:col-span-11", "xl:col-span-11", "2xl:col-span-11"),
                [12] = new("col-span-12", "sm:col-span-12", "md:col-span-12", "lg:col-span-12", "xl:col-span-12", "2xl:col-span-12"),
                Full = new("col-span-full", "sm:col-span-full", "md:col-span-full", "lg:col-span-full", "xl:col-span-full", "2xl:col-span-full")
            },
            RowSpan = new()
            {
                [1] = new("row-span-1", "sm:row-span-1", "md:row-span-1", "lg:row-span-1", "xl:row-span-1", "2xl:row-span-1"),
                [2] = new("row-span-2", "sm:row-span-2", "md:row-span-2", "lg:row-span-2", "xl:row-span-2", "2xl:row-span-2"),
                [3] = new("row-span-3", "sm:row-span-3", "md:row-span-3", "lg:row-span-3", "xl:row-span-3", "2xl:row-span-3"),
                [4] = new("row-span-4", "sm:row-span-4", "md:row-span-4", "lg:row-span-4", "xl:row-span-4", "2xl:row-span-4"),
                [5] = new("row-span-5", "sm:row-span-5", "md:row-span-5", "lg:row-span-5", "xl:row-span-5", "2xl:row-span-5"),
                [6] = new("row-span-6", "sm:row-span-6", "md:row-span-6", "lg:row-span-6", "xl:row-span-6", "2xl:row-span-6"),
                Full = new("row-span-full", "sm:row-span-full", "md:row-span-full", "lg:row-span-full", "xl:row-span-full", "2xl:row-span-full")
            },
            ColStart = new()
            {
                [1] = new("col-start-1", "sm:col-start-1", "md:col-start-1", "lg:col-start-1", "xl:col-start-1", "2xl:col-start-1"),
                [2] = new("col-start-2", "sm:col-start-2", "md:col-start-2", "lg:col-start-2", "xl:col-start-2", "2xl:col-start-2"),
                [3] = new("col-start-3", "sm:col-start-3", "md:col-start-3", "lg:col-start-3", "xl:col-start-3", "2xl:col-start-3"),
                [4] = new("col-start-4", "sm:col-start-4", "md:col-start-4", "lg:col-start-4", "xl:col-start-4", "2xl:col-start-4"),
                [5] = new("col-start-5", "sm:col-start-5", "md:col-start-5", "lg:col-start-5", "xl:col-start-5", "2xl:col-start-5"),
                [6] = new("col-start-6", "sm:col-start-6", "md:col-start-6", "lg:col-start-6", "xl:col-start-6", "2xl:col-start-6"),
                [7] = new("col-start-7", "sm:col-start-7", "md:col-start-7", "lg:col-start-7", "xl:col-start-7", "2xl:col-start-7"),
                [8] = new("col-start-8", "sm:col-start-8", "md:col-start-8", "lg:col-start-8", "xl:col-start-8", "2xl:col-start-8"),
                [9] = new("col-start-9", "sm:col-start-9", "md:col-start-9", "lg:col-start-9", "xl:col-start-9", "2xl:col-start-9"),
                [10] = new("col-start-10", "sm:col-start-10", "md:col-start-10", "lg:col-start-10", "xl:col-start-10", "2xl:col-start-10"),
                [11] = new("col-start-11", "sm:col-start-11", "md:col-start-11", "lg:col-start-11", "xl:col-start-11", "2xl:col-start-11"),
                [12] = new("col-start-12", "sm:col-start-12", "md:col-start-12", "lg:col-start-12", "xl:col-start-12", "2xl:col-start-12"),
                [13] = new("col-start-13", "sm:col-start-13", "md:col-start-13", "lg:col-start-13", "xl:col-start-13", "2xl:col-start-13")
            },
            RowStart = new()
            {
                [1] = new("row-start-1", "sm:row-start-1", "md:row-start-1", "lg:row-start-1", "xl:row-start-1", "2xl:row-start-1"),
                [2] = new("row-start-2", "sm:row-start-2", "md:row-start-2", "lg:row-start-2", "xl:row-start-2", "2xl:row-start-2"),
                [3] = new("row-start-3", "sm:row-start-3", "md:row-start-3", "lg:row-start-3", "xl:row-start-3", "2xl:row-start-3"),
                [4] = new("row-start-4", "sm:row-start-4", "md:row-start-4", "lg:row-start-4", "xl:row-start-4", "2xl:row-start-4"),
                [5] = new("row-start-5", "sm:row-start-5", "md:row-start-5", "lg:row-start-5", "xl:row-start-5", "2xl:row-start-5"),
                [6] = new("row-start-6", "sm:row-start-6", "md:row-start-6", "lg:row-start-6", "xl:row-start-6", "2xl:row-start-6"),
                [7] = new("row-start-7", "sm:row-start-7", "md:row-start-7", "lg:row-start-7", "xl:row-start-7", "2xl:row-start-7")
            },
            ColsSubgrid = "grid-cols-subgrid",
            RowsSubgrid = "grid-rows-subgrid",
            AutoFlow = new()
            {
                Row = "grid-flow-row",
                Col = "grid-flow-col",
                Dense = "grid-flow-dense",
                RowDense = "grid-flow-row-dense",
                ColDense = "grid-flow-col-dense"
            },
            AutoCols = new()
            {
                Auto = "auto-cols-auto",
                Min = "auto-cols-min",
                Max = "auto-cols-max",
                Fr = "auto-cols-fr"
            },
            AutoRows = new()
            {
                Auto = "auto-rows-auto",
                Min = "auto-rows-min",
                Max = "auto-rows-max",
                Fr = "auto-rows-fr"
            },
            JustifyItems = new()
            {
                Start = "justify-items-start",
                Center = "justify-items-center",
                End = "justify-items-end",
                Stretch = "justify-items-stretch"
            },
            JustifySelf = new()
            {
                Start = "justify-self-start",
                Center = "justify-self-center",
                End = "justify-self-end",
                Stretch = "justify-self-stretch"
            }
        };

        var overflow = new TwBlazorOverflow
        {
            Hidden = "overflow-hidden"
        };

        var transition = new TwBlazorTransition
        {
            Colors = $"transition-colors {tokens.ReduceMotion}",
            Transform = $"transition-transform {tokens.ReduceMotion}",
            EaseInOut = "ease-in-out",
            DurationFast = "duration-200",
            DurationSlow = "duration-300"
        };
        transition.ColorsFast = $"{transition.Colors} {transition.DurationFast}";
        transition.ColorsSlow = $"{transition.Colors} {transition.DurationSlow}";
        transition.TransformFast = $"{transition.Transform} {transition.DurationFast}";
        transition.TransformSlow = $"{transition.Transform} {transition.DurationSlow}";

        var typography = new TwBlazorTypography
        {
            Size = new()
            {
                Xxs = "text-[10px]",
                Xs = "text-xs",
                Sm = "text-sm",
                Base = "text-base",
                Lg = "text-lg",
                Xl = "text-xl",
                Xl2 = "text-2xl",
                Xl3 = "text-3xl",
                Xl4 = "text-4xl",
                Xl5 = "text-5xl"
            },
            Weight = new()
            {
                Normal = "font-normal",
                Medium = "font-medium",
                Semibold = "font-semibold",
                Bold = "font-bold"
            },
            AlignCenter = "text-center",
            WrapBreakWord = "wrap-break-word",
            Truncate = "truncate"
        };

        var rounded = new TwBlazorRounded
        {
            None = "rounded-none",
            Sm = "rounded-sm",
            Md = "rounded",
            Lg = "rounded-lg",
            Full = "rounded-full",
            DefaultRounded = Rounded.Lg,
            RoundedTop = new()
            {
                None = "rounded-t-none",
                Sm = "rounded-t-sm",
                Md = "rounded-t",
                Lg = "rounded-t-lg",
                Full = "rounded-t-full"
            },
            RoundedBottom = new()
            {
                None = "rounded-b-none",
                Sm = "rounded-b-sm",
                Md = "rounded-b",
                Lg = "rounded-b-lg",
                Full = "rounded-b-full"
            },
            RoundedStart = new()
            {
                None = "rounded-s-none",
                Sm = "rounded-s-sm",
                Md = "rounded-s",
                Lg = "rounded-s-lg",
                Full = "rounded-s-full"
            },
            RoundedEnd = new()
            {
                None = "rounded-e-none",
                Sm = "rounded-e-sm",
                Md = "rounded-e",
                Lg = "rounded-e-lg",
                Full = "rounded-e-full"
            }
        };

        var shadows = new TwBlazorShadow
        {
            None = "shadow-none",
            Sm = "shadow-sm",
            Md = "shadow",
            Lg = "shadow-lg",
            Xl = "shadow-xl",
            HoverSm = "hover:shadow-sm",
            HoverMd = "hover:shadow",
            HoverLg = "hover:shadow-xl",
            ActiveMd = "active:shadow",
            DefaultShadow = Shadow.Sm
        };

        var borderWidth = new TwBlazorBorderWidth
        {
            None = "border-0",
            Thin = "border",
            Medium = "border-[1.2px]",
            Thick = "border-2",
            AccentEdge = "border-s-4"
        };

        // Combined border home: one width scale plus semantic and neutral color, so a component theme
        // never has to reach into three separate places to build a border class.
        var border = new TwBlazorBorder
        {
            Width = borderWidth,
            Colors = borderColors,
            Neutral = new()
            {
                Base = neutralSurface.Border,
                Subtle = neutralSurface.BorderSubtle,
                Strong = neutralSurface.BorderStrong
            }
        };

        var positioning = new TwBlazorPositioning
        {
            Static = "static",
            Relative = "relative",
            Absolute = "absolute",
            Fixed = "fixed",
            Sticky = "sticky"
        };

        var inset = new TwBlazorInset
        {
            Top = "top-0",
            Bottom = "bottom-0",
            Start = "start-0",
            End = "end-0"
        };

        var textTransform = new TwBlazorTextTransform
        {
            Uppercase = "uppercase",
            Lowercase = "lowercase",
            Capitalize = "capitalize",
            NormalCase = "normal-case"
        };

        var overlayTheme = new TwOverlayTheme
        {
            Popover = new TwPopoverTheme
            {
                Background = neutralSurface.Overlay,
                Border = $"{borderWidth.Thin} {neutralSurface.BorderStrong}",
                TimeRangeSize = $"w-56 {spacing.Padding[2]}",
                ColorSize = $"tw-color-picker-dialog w-64 {spacing.Padding[3]}",
                Root = $"{positioning.Relative} {display.InlineFlex}",
                Panel = $"z-120 w-max max-w-sm {spacing.Padding[4]} {typography.Size.Sm} {neutralText.Heading} {interaction.FocusOutlineNone}",
                Title = $"pe-8 {spacing.MarginBottom[2]} {typography.Size.Base} {typography.Weight.Semibold}",
                CloseButton = $"{positioning.Absolute} top-2 end-2 {typography.Size.Sm}"
            },
            Dialog = new TwDialogTheme
            {
                Background = neutralSurface.Background,
                Backdrop = $"{positioning.Fixed} inset-0 z-110 {display.Flex} overflow-y-auto overscroll-contain {spacing.Padding[4]} {tokens.Backdrop}",
                Surface = $"{positioning.Relative} {display.Flex} {flexbox.Col} {sizing.FullWidth} max-h-[calc(100vh-2rem)] {neutralText.Heading} {neutralSurface.Background}",
                Header = $"{display.Flex} {flexbox.Align.Center} {flexbox.Justify.Between} {spacing.Gap[4]} {flexbox.ShrinkNone} {spacing.InteractiveRowPadding} {neutralSurface.Border}",
                Title = $"{typography.Size.Lg} {typography.Weight.Semibold}",
                CloseButton = string.Empty,
                Content = $"overflow-y-auto {spacing.InteractiveRowPadding}",
                FullScreen = $"{sizing.Full} max-w-none",
                FullWidth = sizing.FullWidth,
                SmallWidth = "sm:max-w-lg",
                MediumWidth = "sm:max-w-xl",
                LargeWidth = "sm:max-w-3xl"
            },
            Tooltip = new TwTooltipTheme
            {
                Wrapper = $"{positioning.Relative} {display.InlineFlex} group",
                Bubble = $"{positioning.Absolute} z-130 w-max max-w-xs {spacing.PaddingX[2]} {spacing.PaddingY[1]} {typography.Size.Xs} {typography.Weight.Medium} {neutralText.Heading} hidden group-hover:block group-focus-visible:block group-has-[:focus-visible]:block group-data-[tw-tooltip-open]:block",
                Dismissed = "!hidden",
                Top = $"bottom-full left-1/2 {spacing.MarginBottom[2]} -translate-x-1/2 after:absolute after:inset-x-0 after:top-full after:h-2 after:content-['']",
                Bottom = $"top-full left-1/2 {spacing.MarginTop[2]} -translate-x-1/2 after:absolute after:inset-x-0 after:bottom-full after:h-2 after:content-['']",
                Left = $"end-full top-1/2 {spacing.MarginEnd[2]} -translate-y-1/2 after:absolute after:inset-y-0 after:start-full after:w-2 after:content-['']",
                Right = $"start-full top-1/2 {spacing.MarginStart[2]} -translate-y-1/2 after:absolute after:inset-y-0 after:end-full after:w-2 after:content-['']",
                Arrow = $"{positioning.Absolute} size-2 rotate-45 pointer-events-none",
                ArrowTop = "-bottom-[5px] left-1/2 -translate-x-1/2 border-t-0 border-l-0",
                ArrowBottom = "-top-[5px] left-1/2 -translate-x-1/2 border-b-0 border-r-0",
                ArrowLeft = "-end-[5px] top-1/2 -translate-y-1/2 border-b-0 border-s-0 rtl:-rotate-45",
                ArrowRight = "-start-[5px] top-1/2 -translate-y-1/2 border-t-0 border-e-0 rtl:-rotate-45"
            }
        };

        #endregion

        return new TwBlazorTheme
        {
            Tokens = tokens,
            Anchor = anchor,
            Position = positioning,
            Inset = inset,
            Display = display,
            Flexbox = flexbox,
            Grid = grid,
            Spacing = spacing,
            Sizing = sizing,
            Interaction = interaction,
            Border = border,
            TextTransform = textTransform,
            Transition = transition,
            Typography = typography,
            Overflow = overflow,
            Colors = new()
            {
                TextColors = text,
                DarkTextColors = darkText,
                HoverColors = hoverColors,
                Transparent = tokens.Transparent,
                LightBackground = background,
                DarkBackground = darkBackground,
                FocusRingBase = $"focus-visible:ring-2 focus-visible:ring-offset-2 {tokens.FocusRingOffset}",
                FocusColors = new()
                {
                    Primary = "focus-visible:ring-purple-500 dark:focus-visible:ring-purple-400",
                    Accent = "focus-visible:ring-fuchsia-500 dark:focus-visible:ring-fuchsia-400",
                    Success = "focus-visible:ring-green-600 dark:focus-visible:ring-green-400",
                    Danger = "focus-visible:ring-red-500 dark:focus-visible:ring-red-400",
                    Warning = "focus-visible:ring-yellow-500 dark:focus-visible:ring-yellow-400",
                    Info = "focus-visible:ring-blue-500 dark:focus-visible:ring-blue-400",
                    Light = "focus-visible:ring-gray-400 dark:focus-visible:ring-gray-300",
                    Dark = "focus-visible:ring-gray-700 dark:focus-visible:ring-gray-300"
                },
                PeerFocusRingBase = "peer-focus-visible:ring-2 peer-focus-visible:ring-offset-2 peer-focus-visible:ring-offset-[oklch(100%_0_0)] dark:peer-focus-visible:ring-offset-[oklch(28%_0.016_252.42)] forced-colors:peer-focus-visible:outline-2 forced-colors:peer-focus-visible:outline-offset-2 forced-colors:peer-focus-visible:outline-[Highlight]",
                PeerFocusColors = new()
                {
                    Primary = "peer-focus-visible:ring-purple-500 dark:peer-focus-visible:ring-purple-400",
                    Accent = "peer-focus-visible:ring-fuchsia-500 dark:peer-focus-visible:ring-fuchsia-400",
                    Success = "peer-focus-visible:ring-green-600 dark:peer-focus-visible:ring-green-400",
                    Danger = "peer-focus-visible:ring-red-500 dark:peer-focus-visible:ring-red-400",
                    Warning = "peer-focus-visible:ring-yellow-500 dark:peer-focus-visible:ring-yellow-400",
                    Info = "peer-focus-visible:ring-blue-500 dark:peer-focus-visible:ring-blue-400",
                    Light = "peer-focus-visible:ring-gray-400 dark:peer-focus-visible:ring-gray-300",
                    Dark = "peer-focus-visible:ring-gray-700 dark:peer-focus-visible:ring-gray-300"
                },
                SurfaceColors = new()
                {
                    Filled = new()
                    {
                        Primary = $"{background.Medium.Primary} hover:bg-purple-700 active:bg-purple-800 {text.Medium.Light}",
                        Accent = "bg-fuchsia-700 hover:bg-fuchsia-800 active:bg-fuchsia-900 text-gray-100",
                        Success = $"{background.Medium.Success} hover:bg-green-700 active:bg-green-800 text-white",
                        Danger = "bg-red-700 hover:bg-red-800 active:bg-red-900 text-gray-100",
                        Warning = $"{background.Medium.Warning} hover:bg-yellow-600 active:bg-yellow-700 {text.Medium.Dark}",
                        Info = $"{background.Medium.Info} hover:bg-blue-700 active:bg-blue-800 {text.Medium.Light}",
                        Light = $"{background.Medium.Light} hover:bg-gray-50 active:bg-gray-100 {text.Medium.Dark}",
                        Dark = $"{background.Dark.Dark} hover:bg-gray-800 active:bg-gray-700 {text.Medium.Light}",
                    },
                    Outlined = new()
                    {
                        Primary = $"{text.Medium.Primary} {darkText.Light.Primary} {tokens.Transparent} {hoverColors.Primary} {borderWidth.Medium} {borderColors.Primary}",
                        Accent = $"{text.Medium.Accent} {darkText.Light.Accent} {tokens.Transparent} {hoverColors.Accent} {borderWidth.Medium} {borderColors.Accent}",
                        Success = $"{text.Medium.Success} {darkText.Light.Success} {tokens.Transparent} {hoverColors.Success} {borderWidth.Medium} {borderColors.Success}",
                        Danger = $"{text.Medium.Danger} {darkText.Light.Danger} {tokens.Transparent} {hoverColors.Danger} {borderWidth.Medium} {borderColors.Danger}",
                        Warning = $"{text.Medium.Warning} {darkText.Light.Warning} {tokens.Transparent} {hoverColors.Warning} {borderWidth.Medium} {borderColors.Warning}",
                        Info = $"{text.Medium.Info} {darkText.Light.Info} {tokens.Transparent} {hoverColors.Info} {borderWidth.Medium} {borderColors.Info}",
                        Light = $"{text.Light.Dark} {tokens.Transparent} {hoverColors.Light} {borderWidth.Medium} {borderColors.Light}",
                        Dark = $"{text.Medium.Dark} {darkText.Light.Dark} {tokens.Transparent} {hoverColors.Dark} {borderWidth.Medium} {neutralSurface.BorderStrong}",
                    },
                    Text = new()
                    {
                        Primary = $"{text.Medium.Primary} {darkText.Light.Primary} {tokens.Transparent} {hoverColors.Primary}",
                        Accent = $"{text.Medium.Accent} {darkText.Light.Accent} {tokens.Transparent} {hoverColors.Accent}",
                        Success = $"{text.Medium.Success} {darkText.Light.Success} {tokens.Transparent} {hoverColors.Success}",
                        Danger = $"{text.Medium.Danger} {darkText.Light.Danger} {tokens.Transparent} {hoverColors.Danger}",
                        Warning = $"{text.Medium.Warning} {darkText.Light.Warning} {tokens.Transparent} {hoverColors.Warning}",
                        Info = $"{text.Medium.Info} {darkText.Light.Info} {tokens.Transparent} {hoverColors.Info}",
                        Light = $"{text.Light.Dark} {tokens.Transparent} {hoverColors.Light}",
                        Dark = $"{text.Dark.Dark} {darkText.Light.Dark} {tokens.Transparent} {hoverColors.Dark}",
                    },
                },
                NeutralSurface = neutralSurface,
                NeutralText = neutralText
            },
            Shadows = shadows,
            Rounded = rounded,
            Components =
            [
                overlayTheme,
                new TwAlertTheme
                {
                    Colors = new()
                    {
                        Primary = $"{background.Light.Primary} {darkBackground.Dark.Primary} {text.Dark.Primary} {darkText.Light.Primary} {borderWidth.AccentEdge} {borderColors.Primary}",
                        Accent = $"{background.Light.Accent} {darkBackground.Dark.Accent} {text.Dark.Accent} {darkText.Light.Accent} {borderWidth.AccentEdge} {borderColors.Accent}",
                        Success = $"{background.Light.Success} {darkBackground.Dark.Success} {text.Dark.Success} {darkText.Light.Success} {borderWidth.AccentEdge} {borderColors.Success}",
                        Danger = $"{background.Light.Danger} {darkBackground.Dark.Danger} {text.Dark.Danger} {darkText.Light.Danger} {borderWidth.AccentEdge} {borderColors.Danger}",
                        Warning = $"{background.Light.Warning} {darkBackground.Dark.Warning} {text.Dark.Warning} {darkText.Light.Warning} {borderWidth.AccentEdge} {borderColors.Warning}",
                        Info = $"{background.Light.Info} {darkBackground.Dark.Info} {text.Dark.Info} {darkText.Light.Info} {borderWidth.AccentEdge} {borderColors.Info}",
                        Light = $"{background.Light.Light} {darkBackground.Dark.Light} {text.Medium.Dark} {darkText.Medium.Dark} {borderWidth.AccentEdge} {borderColors.Light}",
                        Dark = $"{background.Light.Dark} {darkBackground.Dark.Dark} {text.Medium.Dark} {darkText.Light.Dark} {borderWidth.AccentEdge} {borderColors.Dark}",
                    },
                    TextWrapper = $"{flexbox.Flex1} {sizing.MinWidthNone} {typography.WrapBreakWord}",
                    Padding = $"{spacing.PaddingY[4]} {spacing.PaddingX[6]}",
                    DensePadding = $"{spacing.PaddingY[2]} {spacing.PaddingX[3]}",
                    StartIconPadding = "pe-2",
                    EndIconPadding = spacing.PaddingStart[2],
                    Transition = transition.ColorsSlow,
                    DismissButtonSize = $"{sizing.Icon.Xl} {display.Flex} {anchor.Center} {rounded.Full}",
                    DismissButtonSpacingWithEndIcon = spacing.MarginStart[2],
                    DismissButtonColor = $"text-current {tokens.HoverFill} opacity-70 hover:opacity-100 {tokens.FocusRingCurrent} transition-[opacity,background-color] {transition.DurationFast} {tokens.ReduceMotion} {interaction.FocusOutlineNone}"
                },
                new TwAvatarTheme
                {
                    Colors = new()
                    {
                        Primary = $"{background.Medium.Primary} {text.Medium.Light}",
                        Accent = "bg-fuchsia-700 text-gray-100",
                        Success = $"{background.Medium.Success} text-white",
                        Danger = "bg-red-700 text-gray-100",
                        Warning = $"{background.Medium.Warning} {text.Medium.Dark}",
                        Info = $"{background.Medium.Info} {text.Medium.Light}",
                        Light = $"{background.Medium.Light} {text.Medium.Dark}",
                        Dark = $"{background.Dark.Dark} {darkBackground.Medium.Dark} {text.Medium.Light}",
                    },
                    Neutral = $"bg-[oklch(95%_0_0)] dark:bg-[oklch(40%_0.016_253)] {neutralText.Secondary}",
                    Base = $"{display.InlineFlex} {anchor.Center} {flexbox.ShrinkNone} {overflow.Hidden} {typography.Weight.Semibold} leading-none select-none",
                    Small = $"size-8 {typography.Size.Xs}",
                    Medium = $"size-10 {typography.Size.Sm}",
                    Large = $"size-12 {typography.Size.Base}",
                    ExtraLarge = "size-16 text-xl",
                    Image = $"{sizing.Full} object-cover",
                    Icon = "text-[1.25em]"
                },
                new TwBadgeTheme
                {
                    Colors = new()
                    {
                        Primary = $"{background.Medium.Primary} {text.Medium.Light}",
                        Accent = "bg-fuchsia-700 text-gray-100",
                        Success = $"{background.Medium.Success} text-white",
                        Danger = "bg-red-700 text-gray-100",
                        Warning = $"{background.Medium.Warning} {text.Medium.Dark}",
                        Info = $"{background.Medium.Info} {text.Medium.Light}",
                        Light = $"{background.Medium.Light} {text.Medium.Dark}",
                        Dark = $"{background.Dark.Dark} {darkBackground.Medium.Dark} {text.Medium.Light}",
                    },
                    Wrapper = $"{positioning.Relative} {display.InlineFlex} [--badge-inset:0px] has-[>.rounded-full:first-child]:[--badge-inset:6%]",
                    Badge = $"{positioning.Absolute} {display.InlineFlex} {anchor.Center} {flexbox.ShrinkNone} min-w-5 h-5 {spacing.PaddingX[1]} {typography.Size.Xxs} {typography.Weight.Semibold} leading-none tabular-nums ring-2 {tokens.SurfaceRing} {interaction.PointerEventsNone}",
                    Dot = $"{positioning.Absolute} {flexbox.ShrinkNone} size-2.5 {rounded.Full} ring-2 {tokens.SurfaceRing} {interaction.PointerEventsNone}",
                    TopStart = $"top-(--badge-inset) start-(--badge-inset) -translate-x-1/3 -translate-y-1/3 rtl:translate-x-1/3",
                    TopEnd = $"top-(--badge-inset) end-(--badge-inset) translate-x-1/3 -translate-y-1/3 rtl:-translate-x-1/3",
                    BottomStart = $"bottom-(--badge-inset) start-(--badge-inset) -translate-x-1/3 translate-y-1/3 rtl:translate-x-1/3",
                    BottomEnd = $"bottom-(--badge-inset) end-(--badge-inset) translate-x-1/3 translate-y-1/3 rtl:-translate-x-1/3",
                },
                new TwAttachmentTheme
                {
                    Base = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[3]} w-72 max-w-full {spacing.Padding[2]} {borderWidth.Thin} {neutralSurface.Border} {neutralSurface.Background}",
                    Failed = borderColors.Danger,
                    Preview = $"size-10 {flexbox.ShrinkNone} {rounded.Md} object-cover",
                    IconBox = $"{display.Flex} {anchor.Center} size-10 {flexbox.ShrinkNone} {rounded.Md} {tokens.Track} {neutralText.Secondary} {typography.Size.Lg}",
                    Details = $"{display.Flex} {flexbox.Col} {spacing.Gap[1]} {flexbox.Flex1} {sizing.MinWidthNone}",
                    Name = $"truncate {typography.Size.Sm} {typography.Weight.Medium} {neutralText.Heading}",
                    NameLink = $"hover:underline {rounded.Sm} {tokens.FocusRing} {interaction.FocusOutlineNone}",
                    Meta = $"{typography.Size.Xs} {neutralText.Muted}",
                    Error = $"{typography.Size.Xs} {text.Medium.Danger} {darkText.Light.Danger}",
                    Actions = $"{display.Flex} {flexbox.Align.Center} {flexbox.ShrinkNone}"
                },
                new TwBubbleTheme
                {
                    Surface = $"{positioning.Relative} {display.Block} max-w-full {spacing.PaddingX[4]} {spacing.PaddingY[2.5]} {typography.Size.Sm} {typography.WrapBreakWord} text-start",
                    Tip = "before:absolute before:bottom-0 [&.border]:before:-bottom-px before:w-1.5 before:h-2 before:origin-bottom before:bg-inherit before:[border-color:inherit] before:[border-style:inherit] before:[border-bottom-width:inherit] before:content-['']",
                    Soft = new()
                    {
                        Primary = $"{background.Light.Primary} {darkBackground.Dark.Primary} {text.Dark.Primary} {darkText.Light.Primary}",
                        Accent = $"{background.Light.Accent} {darkBackground.Dark.Accent} {text.Dark.Accent} {darkText.Light.Accent}",
                        Success = $"{background.Light.Success} {darkBackground.Dark.Success} {text.Dark.Success} {darkText.Light.Success}",
                        Danger = $"{background.Light.Danger} {darkBackground.Dark.Danger} {text.Dark.Danger} {darkText.Light.Danger}",
                        Warning = $"{background.Light.Warning} {darkBackground.Dark.Warning} {text.Dark.Warning} {darkText.Light.Warning}",
                        Info = $"{background.Light.Info} {darkBackground.Dark.Info} {text.Dark.Info} {darkText.Light.Info}",
                        Light = $"{background.Light.Light} {darkBackground.Dark.Light} {text.Medium.Dark} {darkText.Medium.Dark}",
                        Dark = $"{background.Light.Dark} dark:bg-gray-700 {text.Medium.Dark} {darkText.Light.Dark}",
                    },
                    Filled = new()
                    {
                        Primary = $"{background.Medium.Primary} {text.Medium.Light}",
                        Accent = "bg-fuchsia-700 text-gray-100",
                        Success = $"{background.Medium.Success} text-white",
                        Danger = "bg-red-700 text-gray-100",
                        Warning = $"{background.Medium.Warning} {text.Medium.Dark}",
                        Info = $"{background.Medium.Info} {text.Medium.Light}",
                        Light = $"{background.Medium.Light} {text.Medium.Dark}",
                        Dark = $"{background.Dark.Dark} {darkBackground.Medium.Dark} {text.Medium.Light}",
                    },
                    Outlined = new()
                    {
                        Primary = $"{neutralSurface.Background} {borderColors.Primary} {text.Dark.Primary} {darkText.Light.Primary}",
                        Accent = $"{neutralSurface.Background} {borderColors.Accent} {text.Dark.Accent} {darkText.Light.Accent}",
                        Success = $"{neutralSurface.Background} {borderColors.Success} {text.Dark.Success} {darkText.Light.Success}",
                        Danger = $"{neutralSurface.Background} {borderColors.Danger} {text.Dark.Danger} {darkText.Light.Danger}",
                        Warning = $"{neutralSurface.Background} {borderColors.Warning} {text.Dark.Warning} {darkText.Light.Warning}",
                        Info = $"{neutralSurface.Background} {borderColors.Info} {text.Dark.Info} {darkText.Light.Info}",
                        Light = $"{neutralSurface.Background} {borderColors.Light} {neutralText.Heading}",
                        Dark = $"{neutralSurface.Background} {borderColors.Dark} {neutralText.Heading}",
                    },
                    Neutral = $"bg-[oklch(95%_0_0)] dark:bg-[oklch(40%_0.016_253)] {neutralText.Heading}",
                    NeutralOutlined = $"{neutralSurface.Background} {neutralSurface.BorderStrong} {neutralText.Heading}",
                    StartTail = "rounded-es-none before:-start-1.5 before:[border-inline-start-width:inherit] before:-skew-x-[34deg] rtl:before:skew-x-[34deg]",
                    EndTail = "rounded-ee-none before:-end-1.5 before:[border-inline-end-width:inherit] before:skew-x-[34deg] rtl:before:-skew-x-[34deg]",
                    Reactions = $"{display.Flex} {flexbox.Wrap} {spacing.Gap[2]}",
                    ReactionEmoji = $"{typography.Size.Base} leading-none",
                    ReactionCount = "tabular-nums"
                },
                new TwMarkerTheme
                {
                    Status = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {typography.Size.Sm} {neutralText.Muted}",
                    Icon = $"{display.InlineFlex} {anchor.Center} {sizing.Icon.Md} {flexbox.ShrinkNone}",
                    Pending = neutralText.Subtle,
                    Succeeded = $"{text.Medium.Success} {darkText.Light.Success}",
                    Failed = $"{text.Medium.Danger} {darkText.Light.Danger}",
                    Label = $"{sizing.MinWidthNone} {typography.WrapBreakWord}",
                    Detail = $"{typography.Size.Xs} {neutralText.Muted}",
                    Separator = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[3]} {sizing.FullWidth} {typography.Size.Xs} {neutralText.Muted}",
                    Line = $"{flexbox.Flex1} border-t",
                    LineNeutral = neutralSurface.Border,
                    LineColored = "border-inherit",
                    SeparatorColors = new()
                    {
                        Primary = $"{borderColors.Primary} {text.Medium.Primary} {darkText.Light.Primary}",
                        Accent = $"{borderColors.Accent} {text.Medium.Accent} {darkText.Light.Accent}",
                        Success = $"{borderColors.Success} {text.Medium.Success} {darkText.Light.Success}",
                        Danger = $"{borderColors.Danger} {text.Medium.Danger} {darkText.Light.Danger}",
                        Warning = $"{borderColors.Warning} {text.Medium.Warning} {darkText.Light.Warning}",
                        Info = $"{borderColors.Info} {text.Medium.Info} {darkText.Light.Info}",
                        Light = $"{borderColors.Light} {neutralText.Secondary}",
                        Dark = $"{borderColors.Dark} {neutralText.Heading}",
                    },
                    SeparatorLabel = $"{flexbox.ShrinkNone} {typography.Weight.Medium}"
                },
                new TwMessageTheme
                {
                    Base = $"{display.Flex} {flexbox.Align.End} {spacing.Gap[3]} {sizing.FullWidth}",
                    AvatarSpacer = $"w-8 {flexbox.ShrinkNone}",
                    Content = $"{display.Flex} {flexbox.Col} {spacing.Gap[2]} {sizing.MinWidthNone} max-w-[85%]",
                    Header = $"{display.Flex} {flexbox.Align.Baseline} {spacing.Gap[2]} {typography.Size.Xs}",
                    Author = $"{typography.Weight.Semibold} {neutralText.Heading}",
                    Timestamp = neutralText.Muted,
                    Footer = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[1]} {typography.Size.Xs} {neutralText.Muted}"
                },
                new TwBreadcrumbTheme
                {
                    List = $"{display.InlineFlex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[1]} {typography.Size.Sm}",
                    Item = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[1]} {sizing.MinWidthNone}",
                    Separator = $"{display.InlineFlex} {flexbox.Align.Center} {neutralText.Subtle} select-none",
                    SeparatorIcon = "text-[0.875em] leading-none",
                    Label = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[1.5]} {spacing.PaddingX[1.5]} {spacing.PaddingY[1]} {rounded.Md} {typography.WrapBreakWord}",
                    Link = $"{typography.Weight.Medium} {neutralText.Muted} hover:text-purple-700 dark:hover:text-purple-300 hover:bg-purple-50 dark:hover:bg-purple-500/15 {transition.ColorsFast} {tokens.FocusRing} {interaction.FocusOutlineNone}",
                    Current = $"{typography.Weight.Semibold} {neutralText.Heading}",
                    Icon = $"{flexbox.ShrinkNone} leading-none",
                    CurrentIcon = "text-purple-600 dark:text-purple-400"
                },
                new TwButtonTheme
                {
                    Base = $"{display.InlineFlex} {overflow.Hidden} {anchor.Center} min-h-8 {typography.Size.Sm} {typography.AlignCenter} {transition.ColorsFast} {interaction.FocusOutlineNone} focus-visible:outline-hidden touch-manipulation",
                    Padding = $"{spacing.PaddingX[6]} {spacing.PaddingY[1]}",
                    DensePadding = $"{spacing.PaddingX[3]} {spacing.PaddingY[1]}",
                    IconButton = $"{display.InlineFlex} {anchor.Center} {sizing.Icon.Xl} {typography.Size.Sm} {rounded.Full} {interaction.FocusOutlineNone}",
                    Typography = typography.Weight.Medium,
                    IconTypography = $"{typography.Size.Lg} leading-none",
                    Uppercase = $"{textTransform.Uppercase} tracking-wide",
                    DisabledCursor = interaction.DisabledCursor,
                    ReadonlyCursor = interaction.ReadonlyCursor,
                    DefaultCursor = interaction.PointerCursor,
                    DisabledFilled = $"bg-[oklch(21%_0.006_285.885)]/15 dark:bg-[oklch(97.807%_0.029_256.847)]/15 {tokens.DisabledInk} shadow-none {interaction.DisabledCursor}",
                    DisabledOutlined = $"{tokens.DisabledInk} {tokens.Transparent} {borderWidth.Thin} border-[oklch(21%_0.006_285.885)]/15 dark:border-[oklch(97.807%_0.029_256.847)]/15 {interaction.DisabledCursor}",
                    DisabledText = $"{tokens.DisabledInk} {tokens.Transparent} {interaction.DisabledCursor}"
                },
                new TwCardTheme
                {
                    Container = $"{display.Flex} {flexbox.Col}",
                    Bordered = $"{borderWidth.Thin} {neutralSurface.Border}",
                    Title = $"{typography.Size.Lg} {typography.Weight.Semibold} {typography.WrapBreakWord} {neutralText.Heading}",
                    // flex-1 keeps the footer at the bottom when cards in a grid row differ in height.
                    Content = $"{display.Flex} {flexbox.Col} {flexbox.Flex1} {spacing.Gap[3]} {spacing.PaddingX[6]} {spacing.PaddingY[5]}",
                    Header = $"{display.Flex} {flexbox.Col} {spacing.Gap[1]}",
                    Media = $"{positioning.Relative} {overflow.Hidden}",
                    Image = $"{display.Block} {sizing.FullWidth} aspect-video object-cover",
                    Footer = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[2]} {spacing.PaddingX[6]} {spacing.PaddingY[4]} border-t {neutralSurface.Border}"
                },
                new TwEmptyTheme
                {
                    Base = $"{display.Flex} {flexbox.Col} {anchor.Center} {sizing.FullWidth} {sizing.MinWidthNone} {typography.AlignCenter} {typography.WrapBreakWord}",
                    Outlined = $"{borderWidth.Thin} border-dashed {neutralSurface.Border}",
                    Filled = tokens.Track,
                    Small = $"{spacing.Gap[3]} {spacing.Padding[4]}",
                    Medium = $"{spacing.Gap[4]} {spacing.Padding[8]}",
                    Large = $"{spacing.Gap[5]} {spacing.Padding[12]}",
                    Media = $"{display.Flex} {flexbox.ShrinkNone} {anchor.Center}",
                    Tile = $"{display.InlineFlex} {flexbox.ShrinkNone} {anchor.Center}",
                    TileNeutral = $"{tokens.TrackStrong} {neutralText.Secondary}",
                    TileColors = new()
                    {
                        Primary = $"{background.Light.Primary} {darkBackground.Dark.Primary} {text.Dark.Primary} {darkText.Light.Primary}",
                        Accent = $"{background.Light.Accent} {darkBackground.Dark.Accent} {text.Dark.Accent} {darkText.Light.Accent}",
                        Success = $"{background.Light.Success} {darkBackground.Dark.Success} {text.Dark.Success} {darkText.Light.Success}",
                        Danger = $"{background.Light.Danger} {darkBackground.Dark.Danger} {text.Dark.Danger} {darkText.Light.Danger}",
                        Warning = $"{background.Light.Warning} {darkBackground.Dark.Warning} {text.Dark.Warning} {darkText.Light.Warning}",
                        Info = $"{background.Light.Info} {darkBackground.Dark.Info} {text.Dark.Info} {darkText.Light.Info}",
                        Light = $"{background.Light.Light} {darkBackground.Dark.Light} {text.Medium.Dark} {darkText.Medium.Dark}",
                        Dark = $"{background.Light.Dark} dark:bg-gray-700 {text.Medium.Dark} {darkText.Light.Dark}",
                    },
                    TileSmall = $"size-10 {typography.Size.Lg}",
                    TileMedium = $"size-12 {typography.Size.Xl}",
                    TileLarge = $"size-16 {typography.Size.Xl3}",
                    PlainIcon = neutralText.Muted,
                    PlainIconSmall = typography.Size.Xl3,
                    PlainIconMedium = typography.Size.Xl4,
                    PlainIconLarge = typography.Size.Xl5,
                    Header = $"{display.Flex} {flexbox.Col} {flexbox.Align.Center} {spacing.Gap[1]} {sizing.MaxWidth.Md}",
                    Title = $"{typography.Weight.Semibold} {neutralText.Heading}",
                    TitleSmall = typography.Size.Base,
                    TitleMedium = typography.Size.Lg,
                    TitleLarge = typography.Size.Xl,
                    Description = $"{neutralText.Muted} text-balance",
                    DescriptionSmall = typography.Size.Xs,
                    DescriptionMedium = typography.Size.Sm,
                    DescriptionLarge = typography.Size.Base,
                    Content = $"{sizing.FullWidth} {sizing.MaxWidth.Md} {typography.Size.Sm} {neutralText.Muted}",
                    Actions = $"{display.Flex} {flexbox.Wrap} {anchor.Center} {spacing.Gap[2]}"
                },
                new TwCarouselTheme
                {
                    Container = $"{positioning.Relative} {overflow.Hidden} {sizing.FullWidth}",
                    Viewport = $"{positioning.Relative} {sizing.Full}",
                    Slide = sizing.Full,
                    SlideContent = sizing.Full,
                    ArrowButton = $"{positioning.Absolute} top-1/2 -translate-y-1/2 z-10 text-lg {shadows.Md}",
                    ArrowButtonStart = "start-2",
                    ArrowButtonEnd = "end-2",
                    PlayPauseButton = $"{positioning.Absolute} top-2 end-2 z-10 text-sm {shadows.Md}",
                    IndicatorContainer = $"{positioning.Absolute} bottom-2 inset-x-0 z-10 w-fit mx-auto {display.Flex} {flexbox.Justify.Center} {flexbox.Align.Center} {spacing.Gap[4]} {spacing.PaddingX[4]} {spacing.PaddingY[2]} bg-white/45 dark:bg-black/60 {shadows.Md}",
                    Indicator = $"{positioning.Relative} size-2.5 before:absolute before:-inset-2 before:content-[''] {interaction.PointerCursor} {interaction.FocusOutlineNone} {tokens.FocusRing} focus-visible:ring-offset-2 {tokens.FocusRingOffset} forced-colors:border forced-colors:border-[ButtonText] {transition.ColorsFast}",
                    IndicatorActive = "bg-purple-600 dark:bg-purple-500 forced-colors:bg-[Highlight]",
                    IndicatorInactive = "bg-[oklch(21%_0.006_285.885)]/45 dark:bg-[oklch(97.807%_0.029_256.847)]/50 hover:bg-[oklch(21%_0.006_285.885)]/65 dark:hover:bg-[oklch(97.807%_0.029_256.847)]/70"
                },
                new TwCheckboxTheme
                {
                    Colors = checkBoxRadioButtonColors,
                    Base = $"peer {borderWidth.Thick} {neutralSurface.BorderStrong} {tokens.FocusRing} {interaction.FocusOutlineNone} {transition.ColorsFast} {transition.EaseInOut} {interaction.PointerCursor} appearance-none",
                    Disabled = $"{interaction.DisabledOpacity} {interaction.DisabledCursor}",
                    Hover = $"{tokens.HoverBorder} {interaction.PointerCursor}",
                    LabelBase = $"{display.Flex} {positioning.Relative} {flexbox.Align.Center} {spacing.Gap[2]} min-h-[24px] {tokens.InputLabelText} select-none",
                    LabelInteractiveCursor = interaction.PointerCursor,
                    LabelNonInteractiveCursor = interaction.PointerEventsNone,
                    LabelDisabled = interaction.DisabledOpacity,
                    IconWrapper = $"{positioning.Absolute} opacity-0 peer-checked:opacity-100 translate-x-1/4 rtl:-translate-x-1/4",
                    IndeterminateIconWrapper = $"{positioning.Absolute} translate-x-1/4 rtl:-translate-x-1/4"
                },
                new TwChartTheme
                {
                    Container = $"{display.Flex} {flexbox.Col} {spacing.Gap[3]} {sizing.FullWidth} {sizing.MinWidthNone} {spacing.Margin[0]}",
                    Header = $"{display.Flex} {flexbox.Col} {spacing.Gap[0.5]}",
                    Title = $"{typography.Size.Base} {typography.Weight.Semibold} {neutralText.Heading}",
                    Description = $"{typography.Size.Sm} {neutralText.Muted}",
                    Body = $"{sizing.FullWidth} {sizing.MinWidthNone}",
                    Chart = $"{display.Flex} {flexbox.Col} {spacing.Gap[3]} {sizing.FullWidth} {sizing.MinWidthNone}",
                    Toolbar = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.GapX[4]} {spacing.GapY[2]}",
                    Legend = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.GapX[4]} {spacing.GapY[1]} {tokens.ListReset}",
                    LegendItem = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[2]} {typography.Size.Xs} {neutralText.Secondary}",
                    LegendButton = $"{rounded.Sm} {interaction.PointerCursor} {interaction.FocusOutlineNone} {tokens.FocusRing} {tokens.HoverText} {transition.ColorsFast}",
                    LegendItemHidden = "opacity-50 line-through",
                    LegendSwatch = $"size-2.5 {rounded.Sm} {flexbox.ShrinkNone}",
                    TableToggle = spacing.PushEnd,
                    AxisTitle = $"{typography.Size.Xs} {neutralText.Muted}",
                    XAxisTitle = typography.AlignCenter,
                    Frame = sizing.FullWidth,
                    FrameWithYAxis = $"{display.Grid} grid-cols-[auto_minmax(0,1fr)] {sizing.FullWidth}",
                    YAxis = $"{positioning.Relative} max-w-32 pe-2",
                    AxisSizer = $"{display.Flex} {flexbox.Col} h-0 {overflow.Hidden} invisible",
                    Tick = $"{typography.Size.Xs} leading-none tabular-nums whitespace-nowrap {neutralText.Muted}",
                    YTick = $"{positioning.Absolute} end-2 max-w-full truncate",
                    XAxis = $"{positioning.Relative} h-6",
                    XTick = $"{positioning.Absolute} top-2 truncate",
                    Plot = $"{positioning.Relative} {sizing.FullWidth}",
                    Small = "h-40",
                    Medium = "h-64",
                    Large = "h-96",
                    Square = "aspect-square mx-auto",
                    SquareSmall = "max-w-48",
                    SquareMedium = "max-w-72",
                    SquareLarge = "max-w-md",
                    Canvas = $"{positioning.Absolute} inset-0 {sizing.Full} overflow-visible",
                    Rect = $"{positioning.Absolute} forced-color-adjust-none",
                    RoundedTop = "rounded-t-sm",
                    RoundedBottom = "rounded-b-sm",
                    RoundedLeft = "rounded-l-sm",
                    RoundedRight = "rounded-r-sm",
                    RoundedAll = rounded.Sm,
                    SurfaceRing = $"ring-1 {tokens.SurfaceRing}",
                    Dot = $"{positioning.Absolute} {rounded.Full} ring-2 {tokens.SurfaceRing} forced-color-adjust-none",
                    Glyph = $"{positioning.Absolute} {display.Flex} leading-none",
                    Text = $"{positioning.Absolute} {typography.Size.Xs} leading-none tabular-nums whitespace-nowrap",
                    TextMuted = neutralText.Muted,
                    TextPrimary = neutralText.Heading,
                    TextInverse = "text-white",
                    TextStrong = typography.Weight.Semibold,
                    TextLarge = "text-3xl",
                    TextTruncate = "truncate",
                    FillNone = "fill-none",
                    StrokeHairline = "stroke-1",
                    StrokeNormal = "stroke-2",
                    StrokeThick = "stroke-[6px]",
                    SurfaceStroke = "stroke-2 stroke-[oklch(100%_0_0)] dark:stroke-[oklch(28%_0.016_252.42)]",
                    HitWrapper = "min-w-6 min-h-6 hover:z-10 focus-within:z-10",
                    HitWrapperShaped = interaction.PointerEventsNone,
                    HitShape = $"{positioning.Absolute} inset-0 pointer-events-auto",
                    Hit = $"{positioning.Absolute} inset-0 {rounded.Sm} {interaction.FocusOutlineNone} {tokens.FocusRing} dark:focus-visible:ring-offset-2 dark:focus-visible:ring-offset-[oklch(97.807%_0.029_256.847)]",
                    HitHighlight = $"{positioning.Absolute} inset-0 {rounded.Sm} bg-[oklch(21%_0.006_285.885)]/8 dark:bg-[oklch(97.807%_0.029_256.847)]/10 invisible group-hover:visible group-has-[:focus-visible]:visible group-data-[tw-tooltip-open]:visible {interaction.PointerEventsNone}",
                    Crosshair = $"{positioning.Absolute} inset-y-0 left-1/2 w-px bg-[oklch(21%_0.006_285.885)]/40 dark:bg-[oklch(97.807%_0.029_256.847)]/40 invisible group-hover:visible group-has-[:focus-visible]:visible group-data-[tw-tooltip-open]:visible {interaction.PointerEventsNone}",
                    TooltipTitle = $"{display.Block} {typography.Weight.Semibold}",
                    TooltipRow = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {spacing.MarginTop[1]} font-normal",
                    TooltipKey = $"h-0.5 w-3 {rounded.Full} {flexbox.ShrinkNone}",
                    TooltipLabel = neutralText.Secondary,
                    TooltipValue = $"{spacing.PushEnd} {spacing.PaddingStart[3]} {typography.Weight.Semibold} tabular-nums",
                    TableRowHeader = typography.Weight.Medium,
                    Series =
                    [
                        new() { Background = "bg-purple-600 dark:bg-purple-500", Fill = "fill-purple-600 dark:fill-purple-500", Stroke = "stroke-purple-600 dark:stroke-purple-500", Text = "text-purple-600 dark:text-purple-500" },
                        new() { Background = "bg-orange-600", Fill = "fill-orange-600", Stroke = "stroke-orange-600", Text = "text-orange-600" },
                        new() { Background = "bg-teal-600", Fill = "fill-teal-600", Stroke = "stroke-teal-600", Text = "text-teal-600" },
                        new() { Background = "bg-yellow-700", Fill = "fill-yellow-700", Stroke = "stroke-yellow-700", Text = "text-yellow-700" },
                        new() { Background = "bg-pink-500", Fill = "fill-pink-500", Stroke = "stroke-pink-500", Text = "text-pink-500" },
                        new() { Background = "bg-green-600", Fill = "fill-green-600", Stroke = "stroke-green-600", Text = "text-green-600" },
                        new() { Background = "bg-blue-600 dark:bg-blue-500", Fill = "fill-blue-600 dark:fill-blue-500", Stroke = "stroke-blue-600 dark:stroke-blue-500", Text = "text-blue-600 dark:text-blue-500" },
                        new() { Background = "bg-red-600 dark:bg-red-500", Fill = "fill-red-600 dark:fill-red-500", Stroke = "stroke-red-600 dark:stroke-red-500", Text = "text-red-600 dark:text-red-500" }
                    ],
                    Positive = new() { Background = "bg-green-600", Fill = "fill-green-600", Stroke = "stroke-green-600", Text = "text-green-600" },
                    Negative = new() { Background = "bg-red-600 dark:bg-red-500", Fill = "fill-red-600 dark:fill-red-500", Stroke = "stroke-red-600 dark:stroke-red-500", Text = "text-red-600 dark:text-red-500" },
                    Total = new() { Background = "bg-slate-500 dark:bg-slate-400", Fill = "fill-slate-500 dark:fill-slate-400", Stroke = "stroke-slate-500 dark:stroke-slate-400", Text = "text-slate-500 dark:text-slate-400" },
                    Sequential = new() { Background = "bg-purple-600 dark:bg-purple-500", Fill = "fill-purple-600 dark:fill-purple-500", Stroke = "stroke-purple-600 dark:stroke-purple-500", Text = "text-purple-600 dark:text-purple-500" },
                    Track = new() { Background = "bg-[oklch(91%_0_0)] dark:bg-[oklch(34%_0.016_253)]", Fill = "fill-[oklch(91%_0_0)] dark:fill-[oklch(34%_0.016_253)]", Stroke = "stroke-[oklch(91%_0_0)] dark:stroke-[oklch(34%_0.016_253)]", Text = "text-[oklch(91%_0_0)] dark:text-[oklch(34%_0.016_253)]" },
                    Grid = new() { Background = "bg-[oklch(92%_0_0)] dark:bg-[oklch(32%_0.016_253)]", Fill = "fill-[oklch(92%_0_0)] dark:fill-[oklch(32%_0.016_253)]", Stroke = "stroke-[oklch(92%_0_0)] dark:stroke-[oklch(32%_0.016_253)]", Text = "text-[oklch(92%_0_0)] dark:text-[oklch(32%_0.016_253)]" },
                    Axis = new() { Background = "bg-[oklch(78%_0_0)] dark:bg-[oklch(48%_0.016_253)]", Fill = "fill-[oklch(78%_0_0)] dark:fill-[oklch(48%_0.016_253)]", Stroke = "stroke-[oklch(78%_0_0)] dark:stroke-[oklch(48%_0.016_253)]", Text = "text-[oklch(78%_0_0)] dark:text-[oklch(48%_0.016_253)]" },
                    Ink = new() { Background = "bg-[oklch(21%_0.006_285.885)] dark:bg-[oklch(97.807%_0.029_256.847)]", Fill = "fill-[oklch(21%_0.006_285.885)] dark:fill-[oklch(97.807%_0.029_256.847)]", Stroke = "stroke-[oklch(21%_0.006_285.885)] dark:stroke-[oklch(97.807%_0.029_256.847)]", Text = neutralText.Heading }
                },
                new TwGanttTheme
                {
                    Scroller = $"{sizing.MinWidthNone} overflow-x-auto overflow-y-hidden",
                    YAxisScrolling = "self-start",
                    YAxis = "max-w-64",
                    Clickable = interaction.PointerCursor,
                    Toolbar = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[2]}",
                    Tick = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[1]} max-w-full",
                    TickLabel = typography.Truncate,
                    Toggle = $"{display.InlineFlex} {flexbox.ShrinkNone} {anchor.Center} size-4 {rounded.Sm} {neutralText.Muted} {tokens.HoverText} {interaction.PointerCursor} {interaction.FocusOutlineNone} {tokens.FocusRing} {transition.ColorsFast}",
                    ToggleIcon = $"text-[10px] {transition.TransformFast} rtl:-scale-x-100",
                    ToggleIconOpen = "rotate-90 rtl:scale-x-100",
                    ToggleSpacer = $"{display.InlineBlock} {flexbox.ShrinkNone} size-4",
                    Overlay = $"{positioning.Absolute} inset-0 z-20 {interaction.PointerEventsNone}",
                    Bar = $"group {positioning.Absolute}",
                    Handle = $"{positioning.Absolute} -inset-y-0.5 w-1.5 {rounded.Sm} bg-[oklch(21%_0.006_285.885)]/45 dark:bg-[oklch(97.807%_0.029_256.847)]/55 opacity-0 group-data-[gantt-active]:opacity-100",
                    HandleStart = "left-0",
                    HandleEnd = "right-0",
                    ProgressGrip = $"{positioning.Absolute} top-full -translate-x-1/2 size-0 border-x-[5px] border-b-[6px] border-x-transparent border-b-[oklch(21%_0.006_285.885)] dark:border-b-[oklch(97.807%_0.029_256.847)] opacity-0 group-data-[gantt-active]:opacity-100",
                    LinkDot = $"{positioning.Absolute} top-1/2 size-2.5 -translate-y-1/2 {rounded.Full} border-2 border-[oklch(21%_0.006_285.885)] dark:border-[oklch(97.807%_0.029_256.847)] {neutralSurface.Background} opacity-0 group-data-[gantt-active]:opacity-100",
                    LinkDotStart = "-left-4",
                    LinkDotEnd = "-right-4",
                    Ghost = $"{positioning.Absolute} {rounded.Sm} border-2 border-dashed border-purple-600 dark:border-purple-400 bg-purple-500/15 {interaction.PointerEventsNone}",
                    LinkLine = $"{positioning.Fixed} z-50 h-0.5 origin-left bg-purple-600 dark:bg-purple-400 {interaction.PointerEventsNone}",
                    Links = $"{positioning.Absolute} inset-0 {sizing.Full} overflow-visible",
                    LinkHit = $"[pointer-events:stroke] {interaction.PointerCursor} fill-none stroke-transparent hover:stroke-[oklch(21%_0.006_285.885)]/20 dark:hover:stroke-[oklch(97.807%_0.029_256.847)]/25"
                },
                new TwChipTheme
                {
                    Base = $"{display.InlineFlex} {anchor.Center} {spacing.Gap[1.5]} {typography.Weight.Medium} {shadows.Sm} {transition.ColorsFast} touch-manipulation",
                    CloseButton = $"{display.Flex} {anchor.Center} {sizing.Icon.Sm} {typography.AlignCenter} {tokens.HoverFill} {rounded.Full} {transition.ColorsFast}",
                    ContentButton = $"{display.InlineFlex} {anchor.Center} {spacing.Gap[1.5]} {tokens.Transparent} text-inherit {rounded.Full} {interaction.PointerCursor} {interaction.FocusOutlineNone} {tokens.FocusRingCurrent}",
                    Sm = $"h-5 {spacing.PaddingX[1.5]} {spacing.PaddingY[1]} {typography.Size.Xxs} leading-none",
                    Md = $"h-6 {spacing.PaddingX[2]} {spacing.PaddingY[1]} {typography.Size.Xs} leading-none",
                    Lg = $"h-8 {spacing.PaddingX[2.5]} {spacing.PaddingY[1.5]} {typography.Size.Sm} leading-none"
                },
                new TwCodeBlockTheme
                {
                    Container = $"{overflow.Hidden} {spacing.Padding[1]} {neutralSurface.BackgroundSubtle} {borderWidth.Thin} {neutralSurface.Border}",
                    Header = $"{spacing.PaddingX[2]} {spacing.PaddingY[1]} {typography.Size.Xs} {typography.Weight.Medium} {textTransform.Uppercase} tracking-wide {neutralText.Muted}",
                    Panel = $"{rounded.Md} {typography.Size.Sm} {neutralSurface.Background} {neutralText.Heading} {borderWidth.Thin} {neutralSurface.Border}",
                    Code = $"{rounded.Md} {tokens.FocusRingInset} {interaction.FocusOutlineNone}",
                    CopyButtonWrapper = $"{neutralText.Muted} {tokens.HoverText} {transition.ColorsFast}"
                },
                new TwCollapseTheme
                {
                    Container = $"tw-collapse {borderWidth.Thin} {neutralSurface.Border}",
                    Trigger = $"{display.Flex} {flexbox.Align.Center} {flexbox.Justify.Between} {spacing.Gap[2]} {sizing.FullWidth} {spacing.InteractiveRowPadding} text-start {typography.Weight.Medium} {neutralText.Heading} {neutralSurface.Hover} {tokens.FocusRingInset} {transition.ColorsFast} {interaction.FocusOutlineNone} touch-manipulation",
                    Icon = $"{display.Flex} {flexbox.ShrinkNone} {sizing.Icon.Sm} {spacing.PushEnd} {transition.TransformSlow}",
                    IconOpen = "rotate-180",
                    Content = $"{overflow.Hidden} border-t {neutralSurface.Border} {transition.ColorsSlow}"
                },
                new TwColorPickerTheme
                {
                    Swatch = $"block {flexbox.ShrinkNone} h-7 w-7 {tokens.HairlineRing} {shadows.Sm} transition-[box-shadow,opacity] {transition.DurationFast} {tokens.ReduceMotion}",
                    SwatchDisabled = interaction.DisabledOpacity,
                    SwatchHover = "hover:ring-[oklch(21%_0.006_285.885)]/20 dark:hover:ring-[oklch(97.807%_0.029_256.847)]/25",
                    InputContainer = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]}",
                    DialogPosition = $"{positioning.Fixed} z-120 {spacing.MarginTop[2]}",
                    PreviewSwatch =$"{flexbox.Flex1} {sizing.MinWidthNone} h-6 {rounded.Full} {tokens.HairlineRing} {shadows.Sm}",
                    SelectorSquare = $"{positioning.Relative} {overflow.Hidden} {sizing.FullWidth} h-48 {tokens.HairlineRing} {tokens.FocusRing} {interaction.FocusOutlineNone} cursor-crosshair touch-none",
                    SelectorThumb = $"{positioning.Absolute} {sizing.Icon.Sm} {rounded.Full} border-2 border-white ring-1 ring-black/10 {shadows.Lg} {interaction.PointerEventsNone}",
                    SliderTrack = $"{overflow.Hidden} {sizing.FullWidth} h-2.5 {rounded.Full} {tokens.HairlineRing} {interaction.PointerEventsNone}",
                    SliderThumb = $"{positioning.Absolute} top-1/2 {sizing.Icon.Sm} {rounded.Full} border-2 border-white ring-1 ring-black/10 {shadows.Lg} {interaction.PointerEventsNone}",
                    AlphaLabel = $"{typography.Size.Xs} {typography.Weight.Medium} {neutralText.Secondary}",
                    ActionBar = $"{display.Flex} {flexbox.Justify.End} {spacing.Gap[2]} {spacing.PaddingTop[1]}",
                    ControlRow = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {spacing.Padding[2]} {neutralSurface.BackgroundSubtle}",
                    Body = $"{display.Flex} {flexbox.Col} {spacing.Gap[3]}",
                    SliderRow = $"{flexbox.Flex1} h-6 {rounded.Full} {tokens.FocusRing} {interaction.FocusOutlineNone}",
                    HueSliderTouch = "touch-none",
                    InputColumn = flexbox.Flex1,
                    ModeSwitchButton = "shrink-0 tracking-wide",
                    AlphaReadoutAlign = "text-end"
                },
                new TwDatePickerTheme
                {
                    Header = $"{typography.AlignCenter} {typography.Weight.Medium} {overlayTheme.Popover.Background} border-b {neutralSurface.BorderStrong}",
                    WeekdaysHeader = $"{display.Flex} {anchor.Center} h-8 {typography.Size.Xs} font-normal {neutralText.Muted}",
                    Base = $"{positioning.Fixed} z-120 {flexbox.Row} md:flex-row {flexbox.Align.Center} {spacing.MarginTop[1]} {spacing.PaddingX[2]} {spacing.PaddingBottom[2]} {typography.AlignCenter} {typography.Size.Sm} {typography.Weight.Medium} {transition.ColorsFast} {interaction.PointerCursor}",
                    ActiveClass = $"{tokens.Track} {neutralText.Heading} {typography.Weight.Semibold}",
                    SelectedClass = $"bg-purple-600 hover:bg-purple-700 text-white {typography.Weight.Semibold}",
                    HoverClass = tokens.HoverFill,
                    ButtonClass = $"{display.Flex} {flexbox.Align.Center} {flexbox.Justify.Center} h-8 {sizing.FullWidth} {spacing.Padding[2]} tabular-nums {tokens.FocusRingInset} {interaction.FocusOutlineNone} {transition.ColorsFast}",
                    RangeClass = "bg-purple-100 text-purple-900 dark:bg-purple-500/20 dark:text-purple-100",
                    RangeMonthCaptionClass = $"{spacing.MarginTop[2]} {typography.AlignCenter} {typography.Size.Sm} {typography.Weight.Semibold} {neutralText.Heading}",
                    PrevMonthClass = neutralText.Subtle,
                    DefaultFormat = "dd/MM/yyyy",
                    DefaultDateTimeFormat = "dd/MM/yyyy HH:mm",
                    DefaultDateTimeFormat12Hour = "dd/MM/yyyy hh:mm tt",
                    DefaultRangeSeparator = " - ",
                    IconTriggerWrapper = $"{positioning.Absolute} {inset.Top} {inset.Start} {display.Flex} {flexbox.Align.Center} {spacing.PaddingStart[3]} {interaction.PointerCursor}",
                    IconGlyph = $"{sizing.Icon.Md} {neutralText.Subtle}",
                    TextfieldPadding = $"{spacing.PaddingStart[10]} pe-3",
                    NativeInputAppearance = "appearance-none !flex items-center [&::-webkit-date-and-time-value]:min-h-0 [&::-webkit-date-and-time-value]:text-start [&::-webkit-datetime-edit]:p-0",
                    PanelWidth = "w-67",
                    HeaderControls = $"{display.Flex} {flexbox.Justify.Between} {flexbox.Align.Center} h-9",
                    Body = display.Flex,
                    YearsGrid = $"{display.Grid} grid-cols-5 justify-items-stretch {spacing.Gap[1]} {sizing.FullWidth} {spacing.MarginTop[2]}",
                    MonthsGrid = $"{display.Grid} grid-cols-6 justify-items-stretch {spacing.Gap[1]} {sizing.FullWidth} {spacing.MarginTop[2]}",
                    DualMonthLayout = $"{display.Flex} {flexbox.Col} md:flex-row {spacing.Gap[4]}",
                    DualMonthColumn = "md:flex-1 md:min-w-0",
                    DayGrid = $"{sizing.FullWidth} border-collapse",
                    DayHeaderCellPadding = spacing.Padding[0],
                    DayAbbreviation = "no-underline",
                    RangeStageTabsContainer = $"{display.Flex} {spacing.Gap[1]} {spacing.Padding[1]} {tokens.Track} {spacing.MarginBottom[2]}",
                    RangeStageTabInactive = neutralText.Subtle,
                    PanelMaxHeight = "overflow-y-auto max-h-[calc(100vh-2rem)]",
                    PanelMaxWidth = "overflow-x-auto max-w-[calc(100vw-2rem)]",
                    DualMonthPanelWidth = "md:w-138",
                    StageTabBase = $"{flexbox.Flex1} {spacing.PaddingY[1.5]} {typography.Size.Sm} {typography.Weight.Medium} {typography.AlignCenter} {interaction.PointerCursor} {transition.ColorsFast} {tokens.FocusRing} {interaction.FocusOutlineNone}",
                    StageTabActive = $"{tokens.RaisedSurface} {neutralText.Heading} {shadows.Sm}",
                    HeaderNavButton = $"{spacing.PaddingY[2]} {spacing.PaddingX[4]} text-xl"
                },
                new TwDrawerTheme
                {
                    Root = display.Contents,
                    Backdrop = $"{positioning.Fixed} inset-0 z-105 {tokens.Backdrop} transition-opacity duration-300 ease-out data-[state=closed]:opacity-0 data-[state=closed]:pointer-events-none data-[state=closed]:duration-200 data-[state=closed]:ease-in {tokens.ReduceMotion}",
                    Panel = $"{positioning.Fixed} z-105 {display.Flex} {flexbox.Col} {neutralSurface.Background} {neutralText.Heading} {shadows.Xl} {interaction.FocusOutlineNone} transition-[translate,visibility] duration-300 ease-[cubic-bezier(0.32,0.72,0,1)] data-[state=closed]:invisible data-[state=closed]:duration-200 data-[state=closed]:ease-in {tokens.ReduceMotion}",
                    Start = $"inset-y-0 start-0 h-dvh border-e {neutralSurface.Border} data-[state=closed]:-translate-x-full rtl:data-[state=closed]:translate-x-full",
                    End = $"inset-y-0 end-0 h-dvh border-s {neutralSurface.Border} data-[state=closed]:translate-x-full rtl:data-[state=closed]:-translate-x-full",
                    Top = $"inset-x-0 top-0 {sizing.FullWidth} border-b {neutralSurface.Border} rounded-b-xl data-[state=closed]:-translate-y-full",
                    Bottom = $"inset-x-0 bottom-0 {sizing.FullWidth} border-t {neutralSurface.Border} rounded-t-xl pb-[env(safe-area-inset-bottom)] data-[state=closed]:translate-y-full",
                    SmallWidth = "w-[calc(100%-3rem)] max-w-xs",
                    MediumWidth = "w-[calc(100%-3rem)] max-w-md",
                    LargeWidth = "w-[calc(100%-3rem)] max-w-2xl",
                    FullWidth = sizing.FullWidth,
                    SmallHeight = "max-h-[40dvh]",
                    MediumHeight = "max-h-[70dvh]",
                    LargeHeight = "max-h-[90dvh]",
                    FullHeight = "h-dvh rounded-none",
                    Header = $"{display.Flex} {flexbox.Align.Start} {flexbox.Justify.Between} {spacing.Gap[3]} {flexbox.ShrinkNone} {spacing.PaddingX[5]} {spacing.PaddingTop[5]} {spacing.PaddingBottom[1]}",
                    Heading = $"{flexbox.Flex1} {sizing.MinWidthNone}",
                    Title = $"{typography.Size.Lg} {typography.Weight.Semibold} {typography.WrapBreakWord}",
                    Description = $"{spacing.MarginTop[1]} {typography.Size.Sm} {neutralText.Muted}",
                    CloseButton = $"-me-2 -mt-1 {typography.Size.Lg}",
                    Content = $"{flexbox.Flex1} min-h-0 overflow-y-auto overscroll-contain {spacing.PaddingX[5]} {spacing.PaddingY[4]}",
                    Footer = $"{display.Flex} {flexbox.Wrap} {flexbox.Justify.End} {spacing.Gap[2]} {flexbox.ShrinkNone} border-t {neutralSurface.Border} {spacing.PaddingX[5]} {spacing.PaddingY[4]}"
                },
                new TwFileUploadTheme
                {
                    IconSpacing = spacing.MarginEnd[2],
                    FileList = $"{typography.Size.Sm} {neutralText.Secondary}",
                    FocusRing = "has-[:focus-visible]:ring-2 has-[:focus-visible]:ring-purple-500 dark:has-[:focus-visible]:ring-purple-400 has-[:focus-visible]:ring-offset-2 has-[:focus-visible]:ring-offset-[oklch(100%_0_0)] dark:has-[:focus-visible]:ring-offset-[oklch(28%_0.016_252.42)] forced-colors:has-[:focus-visible]:outline-2 forced-colors:has-[:focus-visible]:outline-offset-2 forced-colors:has-[:focus-visible]:outline-[Highlight]"
                },
                new TwFooterTheme
                {
                    Footer = $"{sizing.FullWidth} {neutralSurface.BackgroundSubtle} {neutralText.Secondary} border-t {neutralSurface.Border}",
                    Container = $"mx-auto w-full max-w-7xl {spacing.PaddingX[6]} {spacing.PaddingY[10]}",
                    Brand = spacing.MarginBottom[8],
                    Sections = $"{display.Grid} grid-cols-2 {spacing.Gap[8]} md:grid-cols-4",
                    Section = sizing.MinWidthNone,
                    SectionTitle = $"{typography.Size.Sm} {typography.Weight.Semibold} {neutralText.Heading}",
                    LinkList = $"{spacing.MarginTop[3]} {display.Flex} {flexbox.Col} {spacing.Gap[2]} {tokens.ListReset}",
                    Link = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[2]} {typography.Size.Sm} {rounded.Sm} underline-offset-4 hover:underline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-current",
                    Content = $"{spacing.MarginTop[8]} first:mt-0",
                    Bottom = $"{spacing.MarginTop[8]} {display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {flexbox.Justify.Between} {spacing.GapX[6]} {spacing.GapY[3]} border-t border-current/15 {spacing.PaddingTop[6]} first:mt-0 first:border-t-0 first:pt-0 {typography.Size.Xs}",
                    Copyright = $"{spacing.Margin[0]} max-w-3xl",
                    BottomLinks = $"{display.Flex} {flexbox.Wrap} {spacing.GapX[4]} {spacing.GapY[2]} {tokens.ListReset}"
                },
                new TwContainerTheme
                {
                    Base = sizing.FullWidth,
                    Centered = "mx-auto",
                    Gutter = $"{spacing.PaddingX[4]} sm:px-6 lg:px-8",
                    DefaultMaxWidth = ContainerSize.Xl7,
                    QueryContainer = "@container",
                    SurfaceDefault = $"{neutralSurface.Background} {neutralText.Heading}",
                    SurfaceSubtle = $"{neutralSurface.BackgroundSubtle} {neutralText.Heading}",
                    SurfaceElevated = $"{neutralSurface.Elevated} {neutralText.Heading}"
                },
                new TwFlexTheme
                {
                    Base = display.Flex,
                    Inline = display.InlineFlex,
                    FullWidth = sizing.FullWidth,
                    FullHeight = sizing.FullHeight,
                    DivideX = "divide-x",
                    DivideY = "divide-y",
                    DivideXReverse = "divide-x-reverse",
                    DivideYReverse = "divide-y-reverse",
                    DivideColor = "divide-[oklch(92%_0_0)] dark:divide-[oklch(40%_0.012_254.09)]",
                    Item = string.Empty,
                    ItemMinWidthZero = sizing.MinWidthNone,
                    ItemPushEnd = spacing.PushEnd,
                    ItemPushEndColumn = spacing.PushBottom
                },
                new TwGridTheme
                {
                    Base = display.Grid,
                    Inline = display.InlineGrid,
                    AutoFit = "grid-cols-[repeat(auto-fit,minmax(min(var(--tw-grid-min),100%),1fr))]",
                    AutoFill = "grid-cols-[repeat(auto-fill,minmax(min(var(--tw-grid-min),100%),1fr))]",
                    Item = sizing.MinWidthNone
                },
                new TwFormTheme
                {
                    Base = $"{display.Flex} {flexbox.Col} {spacing.Gap[4]}",
                    Summary = $"{display.Flex} {flexbox.Col} {spacing.Gap[2]} {spacing.Padding[4]} {rounded.Lg} {borderWidth.AccentEdge} {borderColors.Danger} {background.Lightest.Danger} {darkBackground.Dark.Danger} {tokens.FocusRing} {interaction.FocusOutlineNone}",
                    SummaryTitle = $"{typography.Size.Base} {typography.Weight.Semibold} {text.Dark.Danger} {darkText.Light.Danger}",
                    SummaryList = $"{display.Flex} {flexbox.Col} {spacing.Gap[1]} list-disc {spacing.PaddingStart[5]} {typography.Size.Sm} {text.Dark.Danger} {darkText.Light.Danger}",
                    SummaryLink = $"underline underline-offset-2 hover:no-underline {rounded.Sm} {tokens.FocusRing} {interaction.FocusOutlineNone}"
                },
                new TwIconTheme
                {
                    Colors = new()
                    {
                        Primary = "text-purple-600 dark:text-purple-400",
                        Accent = "text-fuchsia-600 dark:text-fuchsia-400",
                        Success = "text-green-600 dark:text-green-400",
                        Danger = "text-red-600 dark:text-red-400",
                        Warning = "text-[oklch(65%_0.15_80)] dark:text-yellow-400",
                        Info = "text-blue-600 dark:text-blue-400",
                        Light = "text-gray-100 dark:text-white",
                        Dark = "text-gray-950 dark:text-gray-950",
                    },
                    HoverBackground = "hover:bg-current/10 dark:hover:bg-current/15",
                    Pulse = "relative tw-icon-pulse"
                },
                new TwLinkTheme
                {
                    Default = $"underline-offset-2 hover:underline {transition.ColorsFast} {tokens.FocusRing} {interaction.FocusOutlineNone}"
                },
                new TwGroupsTheme
                {
                    Gap = spacing.Gap[2],
                    FieldsetBase = $"{spacing.Padding[0]} {spacing.Margin[0]} border-none",
                    HorizontalLayout = $"{display.Flex} {flexbox.Row} {flexbox.Wrap}",
                    VerticalLayout = $"{display.Flex} {flexbox.Col}",
                    CheckboxGroupDisabled = $"{interaction.DisabledOpacity} {interaction.PointerEventsNone}",
                    RadioGroupDisabled = $"{interaction.DisabledOpacity} {interaction.PointerEventsNone}",
                    ButtonGroupBase = display.InlineFlex,
                    ButtonGroupVertical = flexbox.Col,
                    ButtonGroupHorizontal = $"{flexbox.Row} {flexbox.Wrap}",
                    ButtonGroupFullWidth = sizing.FullWidth,
                    ButtonGroupFullWidthRow = "[&>*]:flex-1",
                    ChipGroupBase = $"{display.Flex} {flexbox.Wrap}",
                    ChipGroupAlignStart = flexbox.Justify.Start,
                    ChipGroupAlignCenter = flexbox.Justify.Center,
                    ChipGroupAlignEnd = flexbox.Justify.End
                },
                new TwInputTheme
                {
                    DefaultInputVariant = InputVariant.Outlined,
                    TextfieldBase = $"{display.Block} {sizing.FullWidth} {sizing.MinWidthNone} max-w-full {neutralText.Heading} placeholder:text-[oklch(21%_0.006_285.885)]/65 dark:placeholder:text-[oklch(97.807%_0.029_256.847)]/65 {transition.ColorsFast} {transition.EaseInOut} {interaction.FocusOutlineNone}",
                    SelectBase = $"{display.Block} {sizing.FullWidth} pe-10 {neutralText.Heading} bg-[url('data:image/svg+xml;charset=utf-8,%3Csvg%20xmlns%3D%22http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%22%20fill%3D%22none%22%20viewBox%3D%220%200%2020%2020%22%3E%3Cpath%20stroke%3D%22%236b7280%22%20stroke-linecap%3D%22round%22%20stroke-linejoin%3D%22round%22%20stroke-width%3D%221.5%22%20d%3D%22m6%208%204%204%204-4%22%2F%3E%3C%2Fsvg%3E')] bg-[length:1.5em_1.5em] bg-[right_0.5rem_center] rtl:bg-[left_0.5rem_center] bg-no-repeat {transition.ColorsFast} appearance-none {interaction.FocusOutlineNone} supports-[appearance:base-select]:[appearance:base-select] supports-[appearance:base-select]:flex supports-[appearance:base-select]:items-center [&::picker(select)]:[appearance:base-select] [&::picker-icon]:hidden [&::picker(select)]:border-[oklch(21%_0.006_285.885)]/25 dark:[&::picker(select)]:border-[oklch(97.807%_0.029_256.847)]/20 [&::picker(select)]:bg-[oklch(100%_0_0)] dark:[&::picker(select)]:bg-[oklch(40%_0.016_253)]",
                    Size = $"{tokens.InputHeight} {typography.Size.Base}",
                    DenseSize = $"{tokens.InputDenseHeight} {typography.Size.Sm}",
                    MultilineSize = $"[--textarea-py:0.75rem] py-(--textarea-py) {typography.Size.Base}",
                    MultilineDenseSize = $"[--textarea-py:0.5rem] py-(--textarea-py) {typography.Size.Sm}",
                    MultilineResize = "resize-y",
                    MultilineAutoGrow = "field-sizing-content resize-none",
                    FieldWrapper = positioning.Relative,
                    FieldStartContent = $"{positioning.Absolute} top-0 start-0 {display.Flex} {flexbox.Align.Center} {interaction.PointerEventsNone}",
                    FieldEndContent = $"{positioning.Absolute} top-0 end-0 {display.Flex} {flexbox.Align.Stretch} {spacing.Gap[1]} py-px pe-px",
                    ClearablePadding = "pe-10",
                    ClearButton = $"{display.InlineFlex} w-8 {flexbox.Align.Center} {flexbox.Justify.Center} {flexbox.ShrinkNone} {neutralText.Secondary} {tokens.HoverText} {tokens.HoverFill} {interaction.PointerCursor} {transition.ColorsFast} {tokens.FocusRing} {interaction.FocusOutlineNone} {tokens.DisabledControl}",
                    ClearButtonIcon = $"{typography.Size.Sm} leading-none",
                    SelectOption = $"{spacing.Padding[3]} dark:bg-gray-800 dark:text-white supports-[appearance:base-select]:[padding-inline:revert] supports-[appearance:base-select]:py-2 supports-[appearance:base-select]:bg-transparent dark:supports-[appearance:base-select]:bg-transparent supports-[appearance:base-select]:hover:bg-[oklch(97%_0_0)] dark:supports-[appearance:base-select]:hover:bg-[oklch(34%_0.018_253)] supports-[appearance:base-select]:checked:bg-purple-50 supports-[appearance:base-select]:checked:text-purple-700 dark:supports-[appearance:base-select]:checked:bg-purple-500/20 dark:supports-[appearance:base-select]:checked:text-purple-300",
                    SelectNativeBackground = "!bg-white dark:!bg-gray-800",
                    SelectDefaultPadding = spacing.PaddingX[3],
                    SelectReadOnlyBackground = "!bg-none",
                    SelectMultiTriggerLayout = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[1]} min-h-10 {spacing.PaddingY[0.5]} {typography.Size.Base}",
                    SelectNativeMultiOverlay = $"{positioning.Absolute} inset-0 {sizing.Full} {spacing.Margin[0]} opacity-0 {interaction.PointerCursor} {interaction.FocusOutlineNone} touch-manipulation",
                    SelectMultiOpenButton = $"{flexbox.Flex1} min-w-[2rem] min-h-8 truncate text-start {tokens.Transparent} border-0 {interaction.FocusOutlineNone}",
                    SelectPanelPosition = $"{positioning.Fixed} z-120 {spacing.MarginTop[2]}",
                    SelectPanelSurface = $"overflow-y-auto max-h-64 {spacing.Padding[1]}",
                    SelectPanelItemText = "[&_label]:!text-[oklch(21%_0.006_285.885)] dark:[&_label]:!text-[oklch(97.807%_0.029_256.847)] [&_fieldset]:gap-0 [&_label]:w-full [&_label]:gap-2 [&_label]:px-2 [&_label]:py-2 [&_label]:text-base [&_input]:sr-only [&_label>span]:hidden [&_label::before]:content-['✓'] [&_label::before]:invisible [&_label::before]:w-4 [&_label::before]:shrink-0 [&_label::before]:text-center [&_label:has(input:checked)::before]:visible [&_label:hover]:bg-[oklch(97%_0_0)] dark:[&_label:hover]:bg-[oklch(34%_0.018_253)] [&_label:has(input:checked)]:bg-purple-50 dark:[&_label:has(input:checked)]:bg-purple-500/20 [&_label:has(input:checked)]:!text-purple-700 dark:[&_label:has(input:checked)]:!text-purple-300 [&_label:has(input:focus-visible)]:ring-2 [&_label:has(input:focus-visible)]:ring-inset [&_label:has(input:focus-visible)]:ring-purple-500 dark:[&_label:has(input:focus-visible)]:ring-purple-400",
                    SelectCustomTrigger = $"{display.Flex} {flexbox.Align.Center} {flexbox.Justify.Between} {spacing.Gap[2]} {sizing.FullWidth} {sizing.MinWidthNone} text-start {neutralText.Heading} {transition.ColorsFast} {interaction.FocusOutlineNone} {interaction.PointerCursor}",
                    SelectCustomPlaceholder = neutralText.Muted,
                    SelectCustomChevron = $"{display.Flex} {anchor.Center} {sizing.Icon.Sm} {flexbox.ShrinkNone} leading-none {neutralText.Muted} {transition.TransformFast}",
                    SelectCustomChevronOpen = "rotate-180",
                    SelectCustomListbox = $"{display.Flex} {flexbox.Col} {spacing.Gap[0.5]} {interaction.FocusOutlineNone}",
                    SelectCustomOption = $"{display.Flex} {flexbox.Align.Center} {flexbox.Justify.Between} {spacing.Gap[2]} {rounded.Md} {spacing.PaddingX[2]} {spacing.PaddingY[2]} {typography.Size.Sm} {neutralText.Heading} {interaction.PointerCursor} select-none data-[active=true]:bg-[oklch(95%_0_0)] dark:data-[active=true]:bg-[oklch(48%_0.016_253)] data-[active=true]:outline-2 data-[active=true]:-outline-offset-2 data-[active=true]:outline-purple-600 dark:data-[active=true]:outline-purple-300 aria-selected:font-semibold",
                    SelectMultiTriggerBase = $"{positioning.Relative} {sizing.FullWidth} {sizing.MinWidthNone} text-start pe-10 {neutralText.Heading} {transition.ColorsFast} {interaction.FocusOutlineNone} {interaction.PointerCursor}",
                    SelectMultiChipsPadding = "ps-0.75",
                    SelectMultiChevron = $"{positioning.Absolute} end-3 top-1/2 -translate-y-1/2 {display.Flex} {sizing.Icon.Sm} leading-none {neutralText.Muted} {transition.TransformFast} {interaction.PointerEventsNone}",
                    SelectCustomCheck = $"{sizing.Icon.Sm} {flexbox.ShrinkNone} text-purple-600 dark:text-purple-300",
                    InputLegendBase = $"{spacing.MarginBottom[3]} {typography.Size.Base} {typography.Weight.Medium} {neutralText.Secondary}",
                    LabelBase = $"{display.Block} {spacing.MarginBottom[2]} {tokens.InputLabelText}",
                    OutlinedBorder = $"{borderWidth.Thin} {neutralSurface.BorderStrong}",
                    FilledBorder = $"border-b {neutralSurface.BorderStrong}",
                    FocusBorder = "focus:border-purple-600 dark:focus:border-purple-400 focus:ring-2 focus:ring-purple-500 dark:focus:ring-purple-400",
                    FocusVisibleBorder = $"focus-visible:border-purple-600 dark:focus-visible:border-purple-400 {tokens.FocusRing}",
                    FocusWithinBorder = "has-[:focus-visible]:border-purple-600 dark:has-[:focus-visible]:border-purple-400 has-[:focus-visible]:ring-2 has-[:focus-visible]:ring-purple-500 dark:has-[:focus-visible]:ring-purple-400",
                    FilledBackgroundColor = neutralSurface.Elevated,
                    ErrorMessage = $"{spacing.MarginTop[2]} {spacing.MarginStart[1]} text-sm leading-4 {typography.Weight.Medium} {text.Medium.Danger} dark:text-rose-300"
                },
                new TwNumericTheme
                {
                    Adornment = $"self-center whitespace-nowrap select-none {neutralText.Secondary}",
                    Button = $"{display.InlineFlex} {flexbox.Align.Center} {flexbox.Justify.Center} {flexbox.ShrinkNone} {neutralText.Secondary} {tokens.HoverText} {tokens.HoverFill} {interaction.PointerCursor} {transition.ColorsFast} {tokens.FocusRing} {interaction.FocusOutlineNone} {tokens.DisabledControl}",
                    ButtonIcon = $"{typography.Size.Sm} leading-none"
                },
                new TwInputGroupTheme
                {
                    Root = $"{display.Flex} {flexbox.Col} {sizing.FullWidth} {sizing.MinWidthNone}",
                    Group = $"{positioning.Relative} {display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {sizing.FullWidth} {sizing.MinWidthNone} {neutralText.Heading} {transition.ColorsFast} has-[>[data-align^=block]]:flex-col has-[>[data-align^=block]]:items-stretch",
                    Padding = spacing.PaddingX[3],
                    DefaultPadding = spacing.PaddingX[0],
                    FocusBorder = "has-[[data-tw-input-group-control]:focus]:border-purple-600 dark:has-[[data-tw-input-group-control]:focus]:border-purple-400 has-[[data-tw-input-group-control]:focus]:ring-2 has-[[data-tw-input-group-control]:focus]:ring-purple-500 dark:has-[[data-tw-input-group-control]:focus]:ring-purple-400",
                    InvalidBorder = "has-[[aria-invalid=true]]:border-red-700 dark:has-[[aria-invalid=true]]:border-rose-300",
                    Disabled = "has-[[data-tw-input-group-control]:disabled]:opacity-40 has-[[data-tw-input-group-control]:disabled]:cursor-not-allowed",
                    Control = $"border-0 {tokens.Transparent} dark:bg-transparent {rounded.None} shadow-none {spacing.PaddingX[0]} focus:border-0 focus-visible:border-0 focus:ring-0 focus-visible:ring-0",
                    ControlRoot = $"{flexbox.Flex1} {sizing.MinWidthNone}",
                    ControlRootOutlinedOffset = "-my-px",
                    ControlRootUnderlinedOffset = "-mb-px",
                    Addon = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {flexbox.ShrinkNone} {typography.Size.Sm} {neutralText.Secondary} whitespace-nowrap",
                    AddonInlineStart = flexbox.OrderFirst,
                    AddonInlineEnd = flexbox.OrderLast,
                    AddonBlockStart = $"{flexbox.OrderFirst} {sizing.FullWidth} {spacing.PaddingTop[2]}",
                    AddonBlockEnd = $"{flexbox.OrderLast} {sizing.FullWidth} {spacing.PaddingBottom[2]}",
                    Text = "whitespace-nowrap select-none",
                    Button = flexbox.ShrinkNone,
                    ButtonDense = $"min-h-6 h-6 {spacing.PaddingX[2]} {spacing.PaddingY[0]} {typography.Size.Xs}",
                    IconButtonDense = sizing.Icon.Lg
                },
                new TwTagInputTheme
                {
                    Field = $"{positioning.Relative} {display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[1]} {sizing.FullWidth} {sizing.MinWidthNone} {spacing.PaddingY[1]} text-start {neutralText.Heading} {transition.ColorsFast} cursor-text",
                    Size = $"min-h-10 {typography.Size.Base}",
                    DenseSize = $"min-h-8 {typography.Size.Sm}",
                    ChipsPadding = "ps-1",
                    TagList = display.Contents,
                    Input = $"{flexbox.Flex1} min-w-24 h-6 {spacing.PaddingX[1]} py-0 border-0 {tokens.Transparent} {neutralText.Heading} placeholder:text-[oklch(21%_0.006_285.885)]/65 dark:placeholder:text-[oklch(97.807%_0.029_256.847)]/65 {interaction.FocusOutlineNone} disabled:cursor-not-allowed",
                    EndContent = $"{positioning.Absolute} inset-y-0 end-0 {display.Flex} {flexbox.Align.Center} pe-1",
                    ClearButton = "h-8",
                    HelperText = $"{spacing.MarginTop[2]} {spacing.MarginStart[1]} {typography.Size.Sm} leading-4 {neutralText.Secondary}"
                },
                new TwTextEditorTheme
                {
                    Root = $"{positioning.Relative} {display.Flex} {flexbox.Col} {sizing.FullWidth} {sizing.MinWidthNone} text-start {neutralText.Heading} {transition.ColorsFast}",
                    Disabled = $"{interaction.DisabledOpacity} {interaction.DisabledCursor}",
                    Toolbar = $"{display.Flex} flex-nowrap overflow-x-auto overscroll-x-contain [scrollbar-width:thin] [&>*]:shrink-0 [&>.contents>*]:shrink-0 {flexbox.Align.Center} {spacing.Gap[1]} {spacing.Padding[1.5]} rounded-t-[inherit] border-b {neutralSurface.Border} {neutralSurface.BackgroundSubtle}",
                    ToolbarGroup = "!gap-0.5 !border-0 !bg-transparent !p-0 !shadow-none",
                    ToolbarSeparator = "mx-1 h-5",
                    BlockSelect = $"w-36 {flexbox.ShrinkNone}",
                    Content = $"{positioning.Relative} min-h-0 overflow-y-auto {spacing.PaddingX[4]} {spacing.PaddingY[3]} {typography.Size.Base} leading-relaxed {typography.WrapBreakWord} {interaction.FocusOutlineNone} data-[empty]:before:content-[attr(data-placeholder)] data-[empty]:before:absolute data-[empty]:before:pointer-events-none data-[empty]:before:text-[oklch(21%_0.006_285.885)]/65 dark:data-[empty]:before:text-[oklch(97.807%_0.029_256.847)]/65",
                    ContentDefaultVariant = "px-0",
                    Typography = "[&>:first-child]:mt-0 [&>:last-child]:mb-0 [&_p]:my-2 [&_h1]:mt-6 [&_h1]:mb-2 [&_h1]:text-2xl [&_h1]:leading-tight [&_h1]:font-bold [&_h1]:tracking-tight [&_h2]:mt-5 [&_h2]:mb-2 [&_h2]:text-xl [&_h2]:leading-snug [&_h2]:font-semibold [&_h2]:tracking-tight [&_h3]:mt-4 [&_h3]:mb-1.5 [&_h3]:text-lg [&_h3]:leading-snug [&_h3]:font-semibold [&_ul]:my-2 [&_ul]:list-disc [&_ul]:ps-6 [&_ol]:my-2 [&_ol]:list-decimal [&_ol]:ps-6 [&_li]:my-1 [&_li]:ps-1 [&_li]:marker:text-current/70 [&_blockquote]:my-4 [&_blockquote]:border-s-[3px] [&_blockquote]:border-current/30 [&_blockquote]:ps-4 [&_blockquote]:italic [&_pre]:my-4 [&_pre]:overflow-x-auto [&_pre]:rounded-lg [&_pre]:border [&_pre]:border-current/10 [&_pre]:bg-current/5 [&_pre]:px-4 [&_pre]:py-3 [&_pre]:font-mono [&_pre]:text-sm [&_pre]:leading-6 [&_a]:font-medium [&_a]:underline [&_a]:decoration-current/40 [&_a]:decoration-1 [&_a]:underline-offset-[3px] [&_a]:hover:decoration-current forced-colors:[&_a]:text-[LinkText]",
                    LinkPanel = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[2]} {spacing.Padding[2]} border-b {neutralSurface.Border} {neutralSurface.BackgroundSubtle}",
                    LinkInput = $"{flexbox.Flex1} min-w-48",
                    LinkInputField = "ps-9",
                    Source = positioning.Relative,
                    SourceInput = $"font-mono {typography.Size.Sm} leading-6 !rounded-none !border-0 !bg-transparent !px-4 !py-3 !shadow-none focus:!ring-0",
                    HelperText = $"{spacing.MarginTop[2]} {spacing.MarginStart[1]} {typography.Size.Sm} leading-4 {neutralText.Secondary}"
                },
                new TwFilterBuilderTheme
                {
                    Base = $"@container {display.Flex} {flexbox.Col} {spacing.Gap[3]} {sizing.MinWidthNone}",
                    Group = $"{display.Flex} {flexbox.Col} {spacing.Gap[3]} {sizing.MinWidthNone}",
                    NestedGroup = $"{display.Flex} {flexbox.Col} {spacing.Gap[3]} {sizing.MinWidthNone} {rounded.Lg} {borderWidth.Thin} {neutralSurface.Border} {neutralSurface.BackgroundSubtle} {spacing.Padding[3]}",
                    GroupHeader = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[2]} min-h-8",
                    GroupTitle = $"me-auto {typography.Size.Sm} {typography.Weight.Medium} {neutralText.Secondary}",
                    Uppercase = "uppercase tracking-wide",
                    LogicGroup = flexbox.ShrinkNone,
                    List = $"{tokens.ListReset} {display.Flex} {flexbox.Col} {spacing.Gap[2]} border-s-2 {neutralSurface.Border} {spacing.PaddingStart[3]} forced-colors:border-[CanvasText]",
                    Item = $"{display.Flex} {flexbox.Col} {spacing.Gap[2]} {sizing.MinWidthNone}",
                    Connector = $"{flexbox.AlignSelf.Start} {rounded.Full} {spacing.PaddingX[2]} {spacing.PaddingY[0.5]} {typography.Size.Xs} {typography.Weight.Semibold} uppercase tracking-wide {tokens.Track} {neutralText.Secondary} forced-colors:border forced-colors:border-[CanvasText]",
                    Rule = $"{display.Flex} {flexbox.Col} {spacing.Gap[2]} {sizing.MinWidthNone} @xl:grid @xl:grid-cols-[minmax(0,1fr)_minmax(0,1fr)_minmax(0,1.25fr)_auto] @xl:items-end",
                    RuleSingleField = "@xl:grid-cols-[minmax(0,1fr)_minmax(0,1.25fr)_auto]",
                    FieldSelect = sizing.MinWidthNone,
                    OperatorField = sizing.MinWidthNone,
                    ValueField = sizing.MinWidthNone,
                    ValueSpacer = $"{display.Hidden} @xl:block",
                    RemoveButton = $"{display.InlineFlex} {anchor.Center} {flexbox.ShrinkNone} {tokens.Transparent} {neutralText.Muted} [&_i]:text-sm hover:bg-red-50 hover:text-red-700 active:bg-red-100 dark:hover:bg-red-500/15 dark:hover:text-red-300 dark:active:bg-red-500/25 forced-colors:text-[ButtonText] forced-colors:hover:text-[Highlight]",
                    RemoveButtonSize = $"{tokens.InputHeight} aspect-square",
                    RemoveButtonDenseSize = $"{tokens.InputDenseHeight} aspect-square",
                    RemoveCell = $"{display.Flex} {flexbox.Justify.End}",
                    Actions = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[2]}",
                    Footer = $"ms-auto {display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[2]}",
                    Empty = $"{rounded.Lg} {borderWidth.Thin} border-dashed {neutralSurface.Border} {spacing.PaddingX[3]} {spacing.PaddingY[4]} {typography.Size.Sm} {typography.AlignCenter} {neutralText.Muted}",
                    ColumnFilterCondition = $"{display.Flex} {flexbox.Col} {spacing.Gap[1.5]} {sizing.MinWidthNone}",
                    ColumnFilterConditionLabel = $"{typography.Size.Sm} {typography.Weight.Medium} {neutralText.Secondary}",
                    ColumnFilterFields = $"{display.Grid} {spacing.Gap[2]} @xs:grid-cols-[minmax(0,1fr)_minmax(0,1.25fr)] @xs:items-start",
                    ColumnFilterLogic = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[3]} {neutralSurface.Border} before:flex-1 before:border-t before:border-inherit after:flex-1 after:border-t after:border-inherit forced-colors:before:border-[CanvasText] forced-colors:after:border-[CanvasText]"
                },
                new TwSpreadsheetTheme
                {
                    Root = $"{positioning.Relative} {display.Flex} {flexbox.Col} {sizing.FullWidth} {sizing.MinWidthNone} text-start {rounded.Lg} {borderWidth.Thin} {neutralSurface.Border} {neutralSurface.Background} {neutralText.Heading}",
                    Toolbar = $"group/sheettoolbar {display.Flex} items-start {spacing.Gap[1]} {spacing.Padding[1.5]} rounded-t-[inherit] border-b {neutralSurface.Border} {neutralSurface.BackgroundSubtle}",
                    ToolbarItems = $"{display.Flex} {flexbox.Flex1} {sizing.MinWidthNone} flex-nowrap {flexbox.Align.Center} {spacing.Gap[1]} overflow-x-auto overscroll-x-contain [scrollbar-width:none] [&::-webkit-scrollbar]:hidden [&>*]:shrink-0 [&>.contents>*]:shrink-0",
                    ToolbarItemsExpanded = "flex-wrap overflow-x-visible",
                    ToolbarMore = $"hidden {flexbox.ShrinkNone} group-data-[overflowing]/sheettoolbar:flex group-data-[expanded]/sheettoolbar:flex",
                    ToolbarGroup = "!gap-0.5 !border-0 !bg-transparent !p-0 !shadow-none",
                    ToolbarSeparator = "mx-1 h-5",
                    FormatSelect = $"w-36 {flexbox.ShrinkNone}",
                    FormulaBar = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {spacing.PaddingX[2]} {spacing.PaddingY[1.5]} border-b {neutralSurface.Border}",
                    NameBox = $"w-20 {flexbox.ShrinkNone} h-8 leading-8 {rounded.Md} {borderWidth.Thin} {neutralSurface.Border} {neutralSurface.BackgroundSubtle} {spacing.PaddingX[2]} {typography.Size.Sm} font-mono tabular-nums {typography.AlignCenter} truncate",
                    FormulaMark = $"{flexbox.ShrinkNone} {typography.Size.Sm} italic {typography.Weight.Semibold} {neutralText.Muted} select-none",
                    FormulaInput = $"{flexbox.Flex1} {sizing.MinWidthNone} h-8 {rounded.Md} {borderWidth.Thin} {neutralSurface.Border} {tokens.Transparent} {spacing.PaddingX[2]} {typography.Size.Sm} font-mono {neutralText.Heading} {interaction.FocusOutlineNone} focus-visible:border-purple-600 dark:focus-visible:border-purple-400 {tokens.FocusRing} read-only:cursor-default",
                    Viewport = $"{positioning.Relative} overflow-auto overscroll-contain scroll-pt-8 scroll-ps-12 {neutralSurface.Background}",
                    Grid = $"group/sheet border-separate border-spacing-0 table-fixed {typography.Size.Sm} {neutralText.Heading} {interaction.FocusOutlineNone}",
                    Corner = $"{positioning.Sticky} top-0 start-0 z-20 h-8 border-e border-b {neutralSurface.Border} {neutralSurface.BackgroundSubtle} {interaction.PointerCursor}",
                    ColumnHeader = $"{positioning.Sticky} top-0 z-10 h-8 border-e border-b {neutralSurface.Border} {neutralSurface.BackgroundSubtle} {typography.Size.Xs} {typography.Weight.Medium} {neutralText.Secondary} {typography.AlignCenter} select-none {interaction.PointerCursor} {transition.ColorsFast}",
                    RowHeader = $"{positioning.Sticky} start-0 z-10 border-e border-b {neutralSurface.Border} {neutralSurface.BackgroundSubtle} {typography.Size.Xs} {typography.Weight.Medium} {neutralText.Secondary} {typography.AlignCenter} tabular-nums select-none {interaction.PointerCursor} {transition.ColorsFast}",
                    HeaderSelected = $"bg-purple-100 dark:bg-purple-900 text-purple-800 dark:text-purple-100 {typography.Weight.Semibold}",
                    Cell = $"{positioning.Relative} max-w-0 overflow-hidden whitespace-nowrap text-ellipsis border-e border-b {neutralSurface.Border} {spacing.PaddingX[2]} leading-tight cursor-cell",
                    CellSelected = "bg-linear-to-r from-purple-500/10 to-purple-500/10 dark:from-purple-400/15 dark:to-purple-400/15",
                    CellActive = "z-[1] outline-2 -outline-offset-2 outline-[oklch(55%_0.006_285.885)] dark:outline-[oklch(68%_0.02_256.847)] group-focus-within/sheet:outline-purple-600 dark:group-focus-within/sheet:outline-purple-300 forced-colors:outline-[Highlight]",
                    CellNumber = "tabular-nums",
                    CellError = "text-red-700 dark:text-rose-300",
                    AlignStart = "text-start",
                    AlignCenter = "text-center",
                    AlignEnd = "text-end",
                    Bold = typography.Weight.Bold,
                    Italic = "italic",
                    Underline = "underline underline-offset-2",
                    CellEditor = $"{positioning.Absolute} inset-0 z-[2] {sizing.FullWidth} h-full {spacing.PaddingX[2]} {typography.Size.Sm} {neutralText.Heading} {neutralSurface.Background} outline-2 -outline-offset-2 outline-purple-600 dark:outline-purple-300 shadow-lg",
                    CellFrozen = neutralSurface.Background,
                    FrozenRowEdge = "shadow-[inset_0_-2px_0_var(--color-gray-400)] dark:shadow-[inset_0_-2px_0_var(--color-gray-500)]",
                    FrozenColumnEdge = "shadow-[inset_-2px_0_0_var(--color-gray-400)] dark:shadow-[inset_-2px_0_0_var(--color-gray-500)] rtl:shadow-[inset_2px_0_0_var(--color-gray-400)] dark:rtl:shadow-[inset_2px_0_0_var(--color-gray-500)]",
                    ResizeHandle = $"{positioning.Absolute} inset-y-0 -end-1 z-[1] w-2 pointer-coarse:w-4 cursor-col-resize touch-none select-none before:absolute before:inset-y-1 before:start-1/2 before:w-px hover:before:w-0.5 hover:before:bg-purple-500 dark:hover:before:bg-purple-400",
                    FontSelect = $"w-40 {flexbox.ShrinkNone}",
                    FontSizeSelect = $"w-20 {flexbox.ShrinkNone}",
                    ColorSwatch = $"{display.InlineBlock} size-4 {flexbox.ShrinkNone} {rounded.Sm} {borderWidth.Thin} border-black/20 dark:border-white/30",
                    Footer = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {spacing.PaddingX[2]} {spacing.PaddingY[1]} rounded-b-[inherit] border-t {neutralSurface.Border} {neutralSurface.BackgroundSubtle}",
                    SheetTabs = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[1]} {flexbox.Flex1} {sizing.MinWidthNone} overflow-x-auto",
                    StatusText = $"hidden sm:flex {spacing.Gap[3]} {typography.Size.Xs} {neutralText.Secondary} tabular-nums whitespace-nowrap",
                    ZoomControls = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[0.5]} {flexbox.ShrinkNone}",
                    ZoomLabel = $"min-w-14 h-8 {spacing.PaddingX[2]} {rounded.Md} {typography.Size.Xs} tabular-nums {neutralText.Secondary} {tokens.HoverText} {tokens.HoverFill} {interaction.PointerCursor} {transition.ColorsFast} {interaction.FocusOutlineNone} {tokens.FocusRing}",
                    SheetTab = $"{display.InlineFlex} {flexbox.Align.Center} {flexbox.ShrinkNone} h-8 min-w-16 {spacing.PaddingX[3]} {rounded.Md} border-b-2 border-transparent {typography.Size.Sm} {neutralText.Secondary} whitespace-nowrap {tokens.HoverText} {tokens.HoverFill} {interaction.PointerCursor} {transition.ColorsFast} {interaction.FocusOutlineNone} {tokens.FocusRingInset}",
                    SheetTabActive = $"{neutralSurface.Background} {neutralText.Heading} {typography.Weight.Semibold} border-purple-600 dark:border-purple-300 shadow-sm",
                    SheetTabInput = $"h-7 w-32 {rounded.Sm} {borderWidth.Thin} border-purple-600 dark:border-purple-400 {neutralSurface.Background} {spacing.PaddingX[2]} {typography.Size.Sm} {neutralText.Heading} {interaction.FocusOutlineNone} {tokens.FocusRing}",
                    ColorItem = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[2]}",
                    FullScreen = "fixed inset-0 z-[100] h-dvh w-screen max-w-none rounded-none border-0",
                    ViewportFullScreen = $"{flexbox.Flex1} min-h-0",
                    RowResizeHandle = $"{positioning.Absolute} inset-x-0 -bottom-1 z-[1] h-2 pointer-coarse:h-4 cursor-row-resize touch-none select-none before:absolute before:inset-x-1 before:top-1/2 before:h-px hover:before:h-0.5 hover:before:bg-purple-500 dark:hover:before:bg-purple-400",
                    TableHeader = "bg-purple-700 dark:bg-purple-800 text-white font-semibold pe-8",
                    TableBand = "bg-purple-50 dark:bg-purple-950",
                    FilterButton = $"{positioning.Absolute} end-1 top-1/2 -translate-y-1/2 {display.InlineFlex} {flexbox.Align.Center} {flexbox.Justify.Center} size-6 {rounded.Sm} bg-current/15 hover:bg-current/25 text-inherit text-xs {interaction.PointerCursor} {interaction.FocusOutlineNone} focus-visible:ring-2 focus-visible:ring-current forced-colors:border forced-colors:border-[ButtonBorder]",
                    FilterButtonActive = "bg-current/30 hover:bg-current/30 ring-1 ring-inset ring-current",
                    DialogBackdrop = $"{positioning.Fixed} inset-0 z-[120] {display.Flex} items-end sm:items-center {flexbox.Justify.Center} {tokens.Backdrop} sm:p-4",
                    Dialog = $"{sizing.FullWidth} sm:max-w-md max-h-[85dvh] overflow-y-auto rounded-t-2xl sm:rounded-xl {neutralSurface.Background} {neutralText.Heading} shadow-xl p-5 pb-[max(1.25rem,env(safe-area-inset-bottom))] sm:pb-5 text-start {interaction.FocusOutlineNone}",
                    DialogTitle = $"{typography.Size.Lg} {typography.Weight.Semibold}",
                    DialogText = $"mt-2 {typography.Size.Sm} {neutralText.Secondary}",
                    DialogBody = $"mt-4 {display.Flex} {flexbox.Col} gap-3",
                    DialogActions = $"mt-6 {display.Flex} flex-col-reverse sm:flex-row sm:justify-end gap-2",
                    DialogButton = "h-11 sm:h-9 w-full sm:w-auto justify-center",
                    FilterList = $"max-h-56 overflow-y-auto {display.Flex} {flexbox.Col} {rounded.Md} {borderWidth.Thin} {neutralSurface.Border} p-1",
                    FilterSort = "grid grid-cols-2 gap-2",
                    DialogHeader = $"{display.Flex} {flexbox.Align.Start} {flexbox.Justify.Between} gap-3",
                    DialogClose = $"-me-2 -mt-1 {display.InlineFlex} {flexbox.Align.Center} {flexbox.Justify.Center} size-9 {flexbox.ShrinkNone} {rounded.Md} {neutralText.Secondary} {tokens.HoverText} {tokens.HoverFill} {interaction.PointerCursor} {transition.ColorsFast} {interaction.FocusOutlineNone} {tokens.FocusRing}",
                    FilterDialog = "sm:max-w-lg",
                    FilterSection = $"{display.Flex} {flexbox.Col} gap-2 pt-4 border-t {neutralSurface.Border} first:pt-0 first:border-t-0",
                    FilterSectionTitle = $"{typography.Size.Xs} {typography.Weight.Semibold} uppercase tracking-wide {neutralText.Muted}",
                    FilterSearch = $"{sizing.FullWidth} h-11 sm:h-9 {rounded.Md} {borderWidth.Thin} {neutralSurface.BorderStrong} {tokens.Transparent} px-3 text-base sm:text-sm {neutralText.Heading} {interaction.FocusOutlineNone} focus-visible:border-purple-600 dark:focus-visible:border-purple-400 {tokens.FocusRing}",
                    FilterItem = $"{rounded.Sm} px-2 py-1.5 {tokens.RowHover}",
                    FilterFooter = $"mt-6 {display.Flex} flex-col-reverse sm:flex-row sm:items-center gap-2",
                    FilterClear = "sm:me-auto",
                    FieldLabel = $"{display.Block} mb-1 {typography.Size.Sm} {typography.Weight.Medium}",
                    FieldInput = $"{sizing.FullWidth} h-11 sm:h-9 {rounded.Md} {borderWidth.Thin} {neutralSurface.BorderStrong} {tokens.Transparent} px-3 text-base sm:text-sm font-mono {neutralText.Heading} {interaction.FocusOutlineNone} focus-visible:border-purple-600 dark:focus-visible:border-purple-400 {tokens.FocusRing}",
                    FieldError = $"mt-1 {typography.Size.Sm} text-red-700 dark:text-rose-300",
                    AddSheetButton = $"{display.InlineFlex} {flexbox.Align.Center} {flexbox.Justify.Center} {flexbox.ShrinkNone} size-8 {rounded.Md} {neutralText.Secondary} {tokens.HoverText} {tokens.HoverFill} {interaction.PointerCursor} {transition.ColorsFast} {interaction.FocusOutlineNone} {tokens.FocusRing}"
                },
                new TwMenuTheme
                {
                    Root = $"{positioning.Relative} {display.InlineFlex}",
                    Panel = $"z-50 min-w-48 max-w-xs overflow-y-auto {rounded.Lg} {borderWidth.Thin} {neutralSurface.Border} {neutralSurface.Background} shadow-lg {spacing.PaddingY[1]} {interaction.FocusOutlineNone}",
                    Item = $"{display.Flex} {sizing.FullWidth} {flexbox.Align.Center} {spacing.Gap[1]} {spacing.PaddingX[3]} {spacing.PaddingY[2]} text-start {typography.Size.Sm} {neutralText.Heading} {tokens.RowHover} focus-visible:bg-[oklch(21%_0.006_285.885)]/5 dark:focus-visible:bg-[oklch(97.807%_0.029_256.847)]/8 {interaction.PointerCursor} {transition.ColorsFast} {interaction.FocusOutlineNone} {tokens.FocusRingInset}",
                    ItemDisabled = $"{interaction.DisabledOpacity} {interaction.DisabledCursor}",
                    ItemIcon = $"{typography.Size.Base} {flexbox.ShrinkNone} {neutralText.Subtle}",
                    CheckIcon = $"{typography.Size.Base} {flexbox.ShrinkNone} text-purple-600 dark:text-purple-300",
                    CheckIconHidden = "invisible",
                    Divider = $"my-1 border-t {neutralSurface.Border}",
                    GroupLabel = $"{spacing.PaddingX[3]} {spacing.PaddingTop[2]} {spacing.PaddingBottom[1]} {typography.Size.Xs} {typography.Weight.Semibold} {neutralText.Muted}",
                    ItemShortcut = $"ms-auto {spacing.PaddingStart[6]} {typography.Size.Xs} tracking-widest {neutralText.Muted}",
                    ItemDestructive = $"{text.Medium.Danger} {darkText.Light.Danger} [&_i]:text-current hover:bg-red-50 dark:hover:bg-red-950/40 focus-visible:bg-red-50 dark:focus-visible:bg-red-950/40",
                    ItemInset = spacing.PaddingStart[8],
                    SubmenuTrigger = "aria-expanded:bg-[oklch(21%_0.006_285.885)]/5 dark:aria-expanded:bg-[oklch(97.807%_0.029_256.847)]/8",
                    SubmenuIcon = $"ms-auto {typography.Size.Xs} {flexbox.ShrinkNone} {neutralText.Subtle}",
                    ContextArea = $"{interaction.FocusOutlineNone} {tokens.FocusRing}"
                },
                new TwSeparatorTheme
                {
                    Base = $"{flexbox.ShrinkNone} forced-colors:border-[CanvasText] [--separator-width:1px]",
                    Horizontal = sizing.FullWidth,
                    Vertical = $"{display.InlineBlock} {flexbox.AlignSelf.Stretch} min-h-4 align-middle",
                    LabeledHorizontal = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[3]} {sizing.FullWidth}",
                    LabeledVertical = $"{display.InlineFlex} {flexbox.Col} {flexbox.Align.Center} {spacing.Gap[2]} {flexbox.AlignSelf.Stretch} min-h-16 align-middle",
                    HorizontalLine = "border-t-(length:--separator-width)",
                    VerticalLine = "border-s-(length:--separator-width)",
                    LabelLine = "border-inherit",
                    LineStretch = flexbox.Flex1,
                    LineInset = $"{flexbox.ShrinkNone} basis-4",
                    Label = $"{sizing.MinWidthNone} {typography.AlignCenter} {typography.WrapBreakWord} {typography.Size.Xs} {typography.Weight.Medium}",
                    Thin = "[--separator-width:1px]",
                    Medium = "[--separator-width:2px]",
                    Thick = "[--separator-width:4px]",
                    Solid = "border-solid",
                    Dashed = "border-dashed",
                    Dotted = "border-dotted",
                    Neutral = $"{neutralSurface.Border} {neutralText.Muted}",
                    Colors = new()
                    {
                        Primary = $"{borderColors.Primary} {text.Medium.Primary} {darkText.Light.Primary}",
                        Accent = $"{borderColors.Accent} {text.Medium.Accent} {darkText.Light.Accent}",
                        Success = $"{borderColors.Success} {text.Medium.Success} {darkText.Light.Success}",
                        Danger = $"{borderColors.Danger} {text.Medium.Danger} {darkText.Light.Danger}",
                        Warning = $"{borderColors.Warning} {text.Medium.Warning} {darkText.Light.Warning}",
                        Info = $"{borderColors.Info} {text.Medium.Info} {darkText.Light.Info}",
                        Light = $"{borderColors.Light} {neutralText.Secondary}",
                        Dark = $"{borderColors.Dark} {neutralText.Heading}",
                    }
                },
                new TwOnThisPageTheme
                {
                    Title = $"{spacing.MarginBottom[3]} {typography.Weight.Semibold} {neutralText.Heading}",
                    List = $"border-s {neutralSurface.Border}",
                    Link = $"{display.Block} -ms-px {spacing.PaddingY[1]} {spacing.PaddingStart[4]} border-s border-transparent {neutralText.Muted} {tokens.HoverText} {tokens.HoverBorderStrong} {transition.ColorsFast} {tokens.FocusRingInset} {interaction.FocusOutlineNone}",
                    LinkCurrent = $"aria-[current=location]:font-medium aria-[current=location]:border-purple-600 dark:aria-[current=location]:border-purple-400 aria-[current=location]:text-[oklch(21%_0.006_285.885)] dark:aria-[current=location]:text-[oklch(97.807%_0.029_256.847)] forced-colors:aria-[current=location]:border-[Highlight]"
                },
                new TwPaginationTheme
                {
                    List = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[1]}",
                    Base = $"{display.Flex} {anchor.Center} tabular-nums select-none {transition.ColorsFast} {tokens.FocusRingInset} {interaction.FocusOutlineNone}",
                    Size = $"{tokens.InputHeight} min-w-10 {spacing.PaddingX[3]} {typography.Size.Sm}",
                    DenseSize = $"{tokens.InputDenseHeight} min-w-8 {spacing.PaddingX[2]} {typography.Size.Sm}",
                    ActiveButton = $"{typography.Weight.Semibold} bg-purple-50 text-purple-700 ring-1 ring-inset ring-purple-600/20 dark:bg-purple-500/20 dark:text-purple-300 dark:ring-purple-400/30 forced-colors:outline forced-colors:outline-2 forced-colors:-outline-offset-2 forced-colors:outline-[Highlight] {interaction.PointerCursor}",
                    Buttons = $"{neutralText.Secondary} {tokens.HoverFill} {tokens.HoverText} {interaction.PointerCursor}",
                    DisabledButton = $"{tokens.DisabledInk} cursor-not-allowed"
                },
                new TwPickListTheme
                {
                    Container = $"{display.Flex} {flexbox.Align.Start} {spacing.Gap[3]}",
                    Column = $"{display.Flex} {flexbox.Col} {spacing.Gap[1]} {flexbox.Flex1} {sizing.MinWidthNone}",
                    ColumnHeader = $"{display.Flex} {flexbox.Align.Center} {flexbox.Justify.Between} {spacing.Gap[1]} min-h-8",
                    Label = $"{typography.Size.Sm} {typography.Weight.Medium} {neutralText.Heading}",
                    ReorderButtons = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[1]}",
                    ReorderButton = $"{neutralText.Muted} {tokens.HoverFill} {tokens.HoverText} {transition.ColorsFast} {tokens.AriaDisabledInk} aria-disabled:hover:bg-transparent dark:aria-disabled:hover:bg-transparent aria-disabled:cursor-not-allowed",
                    TransferButton = $"{borderWidth.Thin} {neutralSurface.BorderStrong} {neutralText.Secondary} {tokens.HoverFill} {tokens.HoverText} {transition.ColorsFast} {tokens.AriaDisabledInk} aria-disabled:border-[oklch(21%_0.006_285.885)]/20 dark:aria-disabled:border-[oklch(97.807%_0.029_256.847)]/20 aria-disabled:hover:bg-transparent dark:aria-disabled:hover:bg-transparent aria-disabled:cursor-not-allowed",
                    TransferButtonColumn = $"{display.Flex} {flexbox.Col} {flexbox.Align.Center} {flexbox.Justify.Center} {flexbox.AlignSelf.Center} {spacing.Gap[2]}",
                    ListBox = $"overflow-y-auto {sizing.FullWidth} h-64 {spacing.Padding[1]} {neutralSurface.Background} {borderWidth.Thin} {neutralSurface.BorderStrong}",
                    ListBoxDisabled = $"{interaction.DisabledOpacity} {interaction.PointerEventsNone}",
                    Item = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {rounded.Md} {spacing.PaddingX[3]} {spacing.PaddingY[2]} {typography.Size.Sm} {neutralText.Heading} {tokens.RowHover} aria-selected:bg-purple-50 aria-selected:text-purple-700 aria-selected:hover:bg-purple-100 dark:aria-selected:bg-purple-500/20 dark:aria-selected:text-purple-300 dark:aria-selected:hover:bg-purple-500/30 {tokens.FocusRingInset} {transition.ColorsFast} {interaction.PointerCursor} select-none {interaction.FocusOutlineNone}",
                    ItemSelected = typography.Weight.Medium,
                    EmptyState = $"{spacing.PaddingX[3]} {spacing.PaddingY[8]} {typography.AlignCenter} {typography.Size.Sm} {neutralText.Subtle}"
                },
                new TwProgressTheme
                {
                    Colors = new()
                    {
                        Primary = "[&::-webkit-progress-value]:bg-purple-600 dark:[&::-webkit-progress-value]:bg-purple-500 [&::-moz-progress-bar]:bg-purple-600 dark:[&::-moz-progress-bar]:bg-purple-500",
                        Accent = "[&::-webkit-progress-value]:bg-fuchsia-600 dark:[&::-webkit-progress-value]:bg-fuchsia-500 [&::-moz-progress-bar]:bg-fuchsia-600 dark:[&::-moz-progress-bar]:bg-fuchsia-500",
                        Success = "[&::-webkit-progress-value]:bg-green-600 dark:[&::-webkit-progress-value]:bg-green-500 [&::-moz-progress-bar]:bg-green-600 dark:[&::-moz-progress-bar]:bg-green-500",
                        Danger = "[&::-webkit-progress-value]:bg-red-600 dark:[&::-webkit-progress-value]:bg-red-500 [&::-moz-progress-bar]:bg-red-600 dark:[&::-moz-progress-bar]:bg-red-500",
                        Warning = "[&::-webkit-progress-value]:bg-yellow-500 dark:[&::-webkit-progress-value]:bg-yellow-400 [&::-moz-progress-bar]:bg-yellow-500 dark:[&::-moz-progress-bar]:bg-yellow-400",
                        Info = "[&::-webkit-progress-value]:bg-blue-600 dark:[&::-webkit-progress-value]:bg-blue-500 [&::-moz-progress-bar]:bg-blue-600 dark:[&::-moz-progress-bar]:bg-blue-500",
                        Light = "[&::-webkit-progress-value]:bg-gray-400 dark:[&::-webkit-progress-value]:bg-gray-300 [&::-moz-progress-bar]:bg-gray-400 dark:[&::-moz-progress-bar]:bg-gray-300",
                        Dark = "[&::-webkit-progress-value]:bg-gray-900 dark:[&::-webkit-progress-value]:bg-gray-100 [&::-moz-progress-bar]:bg-gray-900 dark:[&::-moz-progress-bar]:bg-gray-100"
                    },
                    Base = $"{display.Block} {overflow.Hidden} {sizing.FullWidth} {sizing.MinWidthNone} tabular-nums {tokens.TrackStrong} {borderWidth.Thin} {neutralSurface.BorderStrong} forced-colors:[&::-webkit-progress-value]:bg-[Highlight] forced-colors:[&::-moz-progress-bar]:bg-[Highlight] indeterminate:animate-pulse indeterminate:motion-reduce:animate-none appearance-none [&::-webkit-progress-bar]:rounded-[inherit] [&::-webkit-progress-bar]:bg-transparent [&::-webkit-progress-value]:rounded-[inherit] [&::-webkit-progress-value]:transition-[width] [&::-webkit-progress-value]:{transition.DurationSlow} [&::-moz-progress-bar]:rounded-[inherit] [&::-moz-progress-bar]:transition-[width] [&::-moz-progress-bar]:{transition.DurationSlow}",
                    Small = "h-1.5",
                    Medium = "h-2.5",
                    Large = "h-4",
                    Wrapper = $"{positioning.Relative} {display.Block}",
                    Animated = $"{positioning.Absolute} inset-y-0 start-0 {overflow.Hidden} {interaction.PointerEventsNone} transition-[width] {transition.DurationSlow} tw-wave [--tw-wave-color:rgb(255_255_255/0.7)] dark:[--tw-wave-color:rgb(255_255_255/0.4)]"
                },
                new TwTabTheme
                {
                    TabBase = $"{positioning.Relative} {display.InlineFlex} {anchor.Center} {typography.Weight.Medium} {typography.Size.Sm} {transition.ColorsFast} {tokens.FocusRingInset} {interaction.FocusOutlineNone} touch-manipulation",
                    TabPadding = $"{spacing.PaddingX[6]} {spacing.PaddingY[3]}",
                    TabDensePadding = $"{spacing.PaddingX[4]} {spacing.PaddingY[2]}",
                    ActiveIndicator = "after:absolute after:bottom-0 after:inset-x-3 after:rounded-t-full after:h-0.5 after:bg-current forced-colors:after:bg-[Highlight] after:scale-x-100 after:transition-transform after:duration-200 after:motion-reduce:transition-none",
                    InactiveIndicator = $"{neutralText.Muted} {tokens.HoverText} {tokens.RowHover} after:absolute after:bottom-0 after:inset-x-3 after:rounded-t-full after:h-0.5 after:bg-current after:scale-x-0 after:transition-transform after:duration-200 after:motion-reduce:transition-none",
                    DisabledTab = $"{neutralText.Muted} {interaction.DisabledOpacity} {interaction.DisabledCursor}",
                    TabListContainer = $"{display.Flex} {flexbox.Wrap} {overflow.Hidden} {borderWidth.Thin} {neutralSurface.Border}",
                    PanelContainer = $"{spacing.PaddingX[6]} {spacing.PaddingY[5]} border-x border-b {neutralSurface.Border} {tokens.FocusRingInset} {interaction.FocusOutlineNone}",
                    Background = neutralSurface.Background,
                    IsolatedTabListContainer = $"{display.InlineFlex} {flexbox.Wrap} max-w-full {spacing.Gap[1]} {spacing.Padding[1]} {tokens.Track} {borderWidth.Thin} {neutralSurface.Border}",
                    IsolatedTab = string.Empty,
                    IsolatedTabPadding = $"{spacing.PaddingX[4]} {spacing.PaddingY[1.5]}",
                    IsolatedTabDensePadding = $"{spacing.PaddingX[3]} {spacing.PaddingY[1]}",
                    IsolatedActiveTab = $"{tokens.RaisedSurface} {shadows.Sm} {tokens.HairlineRing} forced-colors:underline forced-colors:decoration-2 forced-colors:underline-offset-4",
                    IsolatedInactiveTab = $"{neutralText.Muted} {tokens.HoverText} {tokens.HoverFill}",
                    IsolatedPanelContainer = $"{spacing.MarginTop[4]} {rounded.Lg} {tokens.FocusRing} {interaction.FocusOutlineNone}",
                    TabBar = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} gap-x-4 gap-y-3",
                    TabBarContent = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[3]} {spacing.PushEnd}",
                    ScrollContainer = $"{positioning.Relative} {display.Flex} {sizing.MinWidthNone} max-w-full",
                    // The tablist's own padding leaves room for the active tab's ring and shadow, which the scrolling
                    // box would otherwise clip. The scroll padding keeps a focused tab clear of the scroll buttons.
                    ScrollableTabList = "flex-nowrap min-w-0 overflow-x-auto overscroll-x-contain scroll-px-10 [scrollbar-width:none] [&::-webkit-scrollbar]:hidden",
                    ScrollButton = $"{positioning.Absolute} top-1/2 z-10 -translate-y-1/2 {display.InlineFlex} size-7 {flexbox.Align.Center} {flexbox.Justify.Center} {rounded.Full} {typography.Size.Xs} {tokens.RaisedSurface} {shadows.Sm} {tokens.HairlineRing} {neutralText.Secondary} {tokens.HoverText} {transition.ColorsFast} {interaction.PointerCursor}",
                    ScrollButtonStart = "start-1",
                    ScrollButtonEnd = "end-1",
                },
                new TwBarcodeTheme
                {
                    Base = $"{display.InlineFlex} {flexbox.Col} {flexbox.Align.Center} {flexbox.ShrinkNone} max-w-full forced-color-adjust-none",
                    Background = "bg-white",
                    Foreground = "text-black",
                    Text = $"font-mono {typography.Size.Xs} tracking-widest {spacing.PaddingBottom[1]}",
                    Small = "h-10 max-w-full",
                    Medium = "h-16 max-w-full",
                    Large = "h-24 max-w-full"
                },
                new TwQrCodeTheme
                {
                    Base = $"{display.InlineBlock} {flexbox.ShrinkNone} forced-color-adjust-none",
                    Background = "bg-white dark:bg-transparent",
                    Foreground = "text-black dark:text-white",
                    Small = "size-24",
                    Medium = "size-40",
                    Large = "size-56",
                    ExtraLarge = "size-72"
                },
                new TwSkeletonTheme
                {
                    Base = $"{display.Block} {positioning.Relative} {overflow.Hidden} {tokens.Placeholder}",
                    Text = $"{sizing.FullWidth} h-4",
                    Circle = "size-12",
                    Rectangle = $"{sizing.FullWidth} h-24",
                    MeasuringWrapper = "invisible",
                    Pulse = "animate-pulse motion-reduce:animate-none",
                    Wave = "tw-wave"
                },
                new TwSidebarTheme
                {
                    SkipLink = "focus:not-sr-only focus:absolute focus:top-2 focus:start-2 focus:z-140 focus:px-3 focus:py-2 focus:text-sm focus:font-medium focus:bg-[oklch(100%_0_0)] dark:focus:bg-[oklch(40%_0.016_253)] focus:text-[oklch(21%_0.006_285.885)] dark:focus:text-[oklch(97.807%_0.029_256.847)] focus:rounded focus:shadow-lg",
                    MobileOverlay = $"inset-0 z-90 lg:hidden {tokens.Backdrop}",
                    DrawerCloseButton = "lg:hidden absolute top-2 end-2 text-lg",
                    MobileClosed = "-translate-x-full rtl:translate-x-full",
                    MobileOpen = "lg:relative translate-x-0",
                    NavigationList = $"overflow-y-auto {spacing.PaddingBottom[6]}",
                    // -mt-4 cancels the sidebar's top padding so the header row starts flush with the top bar.
                    Header = $"{display.Flex} {flexbox.Align.Center} {flexbox.ShrinkNone} h-14 -mt-4",
                    Search = $"{positioning.Relative} {spacing.MarginTop[3]}",
                    SearchIcon = $"{positioning.Absolute} start-3 top-1/2 z-10 -translate-y-1/2 {typography.Size.Sm} leading-none {neutralText.Muted} {interaction.PointerEventsNone}",
                    SearchInput = $"h-9 ps-9 border-transparent dark:border-transparent {tokens.Track}",
                    SearchInputVariant = InputVariant.Outlined,
                    NavbarFixedInset = "left-0 right-0",
                    NavbarNavigationResponsive = "lg:flex lg:flex-1 lg:flex-row lg:w-auto lg:p-0 lg:bg-transparent lg:shadow-none",
                    NavbarNavigationExpanded = "flex flex-1",
                    NavigationItemToggleLabel = "me-auto text-start",
                    NavigationItemToggleIcon = "transition-transform",
                    Navbar = $"{display.Flex} z-40 {flexbox.Align.Center} {flexbox.ShrinkNone} {sizing.FullWidth} min-h-14 {spacing.PaddingX[4]} {spacing.PaddingY[2]} {neutralSurface.Background} {neutralText.Heading} border-b {neutralSurface.Border}",
                    NavbarContent = $"{display.Flex} {flexbox.Wrap} {flexbox.Align.Center} {spacing.Gap[4]} {sizing.FullWidth}",
                    NavbarBrand = flexbox.ShrinkNone,
                    NavbarNavigation = $"{flexbox.Align.Center} {spacing.Gap[2]}",
                    NavbarActions = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {spacing.PushEnd}",
                    NavbarActionsCollapsible = "max-lg:ms-0 max-lg:mt-2 max-lg:flex-wrap max-lg:justify-center max-lg:border-t max-lg:border-current/15 max-lg:pt-3",
                    NavbarToggle = $"lg:hidden {spacing.PushEnd} -me-2 size-11 {flexbox.ShrinkNone} text-2xl",
                    NavbarToggleIcon = $"text-xl {neutralText.Secondary} {tokens.HoverText} {transition.ColorsFast}",
                    NavbarLink = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[2]} {spacing.PaddingX[3]} {spacing.PaddingY[1.5]} {typography.Size.Sm} {typography.Weight.Medium} {neutralText.Secondary} {tokens.HoverFill} {tokens.HoverText} {rounded.Md} {transition.ColorsFast} {tokens.FocusRing} {interaction.FocusOutlineNone}",
                    NavbarLinkCollapsible = "max-lg:w-full max-lg:min-h-11 max-lg:px-3 max-lg:text-base",
                    NavbarLinkActive = $"{tokens.Track} {neutralText.Heading}",
                    NavbarMobileMenu = "max-lg:basis-full max-lg:-mx-4 max-lg:-mt-2 max-lg:-mb-2 max-lg:max-h-[calc(100dvh-3.5rem)] max-lg:overflow-y-auto max-lg:overscroll-contain max-lg:items-stretch max-lg:gap-1 max-lg:border-t max-lg:border-current/15 max-lg:px-2 max-lg:py-2 max-lg:[&>a]:flex max-lg:[&>a]:min-h-11 max-lg:[&>a]:w-full max-lg:[&>a]:items-center max-lg:[&>a]:px-3 max-lg:[&>a]:text-base",
                    Sidebar = $"z-100 overflow-auto scrollbar-gutter-stable overscroll-contain {flexbox.ShrinkNone} h-dvh w-64 {spacing.Padding[4]} {neutralSurface.Background} border-e {neutralSurface.Border} {transition.TransformFast} {transition.EaseInOut}",
                    NavigationItemBase = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]} {sizing.MinWidthNone} {spacing.PaddingX[3]} {spacing.PaddingY[2]} {typography.Size.Sm} {neutralText.Secondary} {neutralSurface.Hover} {tokens.FocusRingInset} {transition.ColorsFast} {interaction.FocusOutlineNone} {interaction.PointerCursor}",
                    NavigationItemActive = $"{tokens.Track} {neutralText.Heading}",
                    NavigationItemCurrent = $"{positioning.Relative} before:absolute before:inset-y-2 before:start-1 before:w-1 before:rounded-full before:bg-linear-to-b before:from-purple-600 before:to-fuchsia-500 forced-colors:before:bg-[Highlight]",
                    NavigationItemParent = typography.Weight.Semibold,
                    NavigationItemIcon = flexbox.ShrinkNone,
                    NavigationItemContent = $"{display.InlineFlex} {flexbox.Align.Center} {flexbox.ShrinkNone} {spacing.PushEnd}",
                    NavigationDropdownContainer = neutralSurface.BackgroundSubtle,
                    NavigationItemActiveLevelDeep = $"border-s-2 {border.Neutral.Strong}",
                    NavigationDropdownContainerDeep = string.Empty,
                    NavigationGroupRailDeep = $"border-s-2 {border.Neutral.Strong}",
                    MainContent = $"overflow-y-auto scrollbar-gutter-stable start-0 {flexbox.Flex1} {sizing.FullWidth} {tokens.FocusRingInset} {interaction.FocusOutlineNone} transition-[margin] {transition.DurationFast} {tokens.ReduceMotion} {transition.EaseInOut}",
                    MainContentRoot = $"{display.Flex} overflow-x-hidden {flexbox.Col} h-dvh {sizing.FullWidth} {tokens.Transparent} {neutralSurface.Body} {neutralText.Heading} transition-[margin] {transition.DurationFast} {tokens.ReduceMotion} {transition.EaseInOut}"
                },
                new TwTreeListTheme
                {
                    Container = $"{display.Flex} {flexbox.Col} {typography.Size.Sm}",
                    Group = $"{display.Flex} {flexbox.Col} {spacing.Gap[0.5]} {spacing.MarginTop[0.5]} {spacing.MarginStart[3]} {spacing.PaddingStart[2]} border-s {neutralSurface.Border}",
                    Row = $"group/row {display.Flex} {flexbox.Align.Center} {spacing.Gap[1]} {sizing.MinWidthNone} {rounded.Md} {spacing.PaddingX[2]} {spacing.PaddingY[1.5]} {typography.Size.Sm} {neutralText.Heading} {tokens.RowHover} [li:focus-visible>&]:ring-inset [li:focus-visible>&]:ring-2 [li:focus-visible>&]:ring-purple-500 dark:[li:focus-visible>&]:ring-purple-400 forced-colors:[li:focus-visible>&]:outline-2 forced-colors:[li:focus-visible>&]:-outline-offset-2 forced-colors:[li:focus-visible>&]:outline-[Highlight] {transition.ColorsFast} {interaction.PointerCursor}",
                    RowDisabled = $"{interaction.DisabledOpacity} {interaction.PointerEventsNone}",
                    ToggleSlot = $"{display.InlineFlex} {flexbox.ShrinkNone} {flexbox.Align.Center} {flexbox.Justify.Center} size-6",
                    ToggleIcon = $"{display.InlineFlex} {flexbox.ShrinkNone} {flexbox.Align.Center} {flexbox.Justify.Center} size-6 {rounded.Full} {neutralText.Muted} {tokens.HoverFill} {tokens.HoverText} transition-[transform,background-color,color] {transition.DurationFast} {tokens.ReduceMotion}",
                    ToggleIconOpen = "rotate-90 rtl:-rotate-90",
                    Label = "truncate",
                    ItemIcon = $"{display.InlineFlex} {flexbox.ShrinkNone} {flexbox.Align.Center} {flexbox.Justify.Center} {sizing.Icon.Sm} {neutralText.Muted}",
                    CheckboxWrapper = $"{display.InlineFlex} {flexbox.Align.Center} {flexbox.ShrinkNone} h-4",
                    ItemOutline = "outline-hidden"
                },
                new TwRadioButtonTheme
                {
                    Colors = checkBoxRadioButtonColors,
                    Base = $"peer {sizing.Icon.Md} {rounded.Full} {borderWidth.Thick} {neutralSurface.BorderStrong} {tokens.FocusRing} {interaction.FocusOutlineNone} {transition.ColorsFast} {transition.EaseInOut} {interaction.PointerCursor} appearance-none",
                    Disabled = $"{interaction.DisabledOpacity} {interaction.DisabledCursor}",
                    Hover = $"{tokens.HoverBorder} {interaction.PointerCursor}",
                    LabelBase = $"{display.Flex} {positioning.Relative} {flexbox.Align.Center} {spacing.Gap[2]} min-h-[24px] {tokens.InputLabelText} select-none",
                    LabelInteractiveCursor = interaction.PointerCursor,
                    LabelNonInteractiveCursor = interaction.PointerEventsNone,
                    LabelDisabled = interaction.DisabledOpacity,
                    IconWrapper = $"{positioning.Absolute} start-0 {display.Flex} {flexbox.Align.Center} {flexbox.Justify.Center} {sizing.Icon.Md} opacity-0 peer-checked:opacity-100 {interaction.PointerEventsNone}"
                },
                new TwRatingTheme
                {
                    Colors = new()
                    {
                        Primary = "text-purple-600 dark:text-purple-400",
                        Accent = "text-fuchsia-600 dark:text-fuchsia-400",
                        Success = "text-green-600 dark:text-green-400",
                        Danger = "text-red-600 dark:text-red-400",
                        Warning = "text-amber-600 dark:text-amber-400",
                        Info = "text-blue-600 dark:text-blue-400",
                        Light = "text-gray-100 dark:text-white",
                        Dark = "text-gray-950 dark:text-gray-950",
                    },
                    Base = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[0.5]} {rounded.Sm} select-none touch-manipulation",
                    EmptyFocusRing = "has-[input[data-rating-empty]:focus-visible]:ring-2 has-[input[data-rating-empty]:focus-visible]:ring-purple-500 dark:has-[input[data-rating-empty]:focus-visible]:ring-purple-400",
                    Item = $"{positioning.Relative} {display.InlineFlex} {flexbox.ShrinkNone} {rounded.Sm} leading-none",
                    ItemFocusRing = "has-[input:focus-visible]:ring-2 has-[input:focus-visible]:ring-purple-500 dark:has-[input:focus-visible]:ring-purple-400",
                    ItemHover = $"{transition.TransformFast} {transition.EaseInOut} hover:scale-115 motion-reduce:hover:scale-100",
                    Visual = $"{positioning.Relative} {display.InlineFlex} {interaction.PointerEventsNone}",
                    Empty = "text-[oklch(21%_0.006_285.885)]/30 dark:text-[oklch(97.807%_0.029_256.847)]/30 forced-colors:text-[GrayText]",
                    Clip = $"{positioning.Absolute} inset-y-0 start-0 {display.Flex} {overflow.Hidden} whitespace-nowrap",
                    Filled = $"{flexbox.ShrinkNone} forced-colors:text-[Highlight]",
                    Pop = "tw-rating-pop",
                    Input = "sr-only",
                    HalfTarget = $"{positioning.Absolute} inset-y-0 start-0 z-10 w-1/2 {interaction.PointerCursor}",
                    FullTarget = $"{positioning.Absolute} inset-0 {interaction.PointerCursor}",
                    Disabled = $"{interaction.DisabledOpacity} {interaction.DisabledCursor}",
                    Small = "text-lg",
                    Medium = "text-2xl",
                    Large = "text-4xl"
                },
                new TwOtpTheme
                {
                    Field = $"{positioning.Relative} {display.InlineFlex} {flexbox.ShrinkNone} max-w-full select-none touch-manipulation",
                    Slots = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]}",
                    Slot = $"group/otp-slot {positioning.Relative} {display.Flex} {flexbox.Align.Center} {flexbox.Justify.Center} {flexbox.ShrinkNone} {borderWidth.Thin} {neutralSurface.BorderStrong} {neutralSurface.Background} {neutralText.Heading} {typography.Weight.Semibold} tabular-nums leading-none {transition.ColorsFast} {transition.EaseInOut}",
                    SlotActive = "data-[active]:z-10 data-[active]:border-purple-600 dark:data-[active]:border-purple-400 data-[active]:ring-2 data-[active]:ring-purple-500 dark:data-[active]:ring-purple-400 forced-colors:data-[active]:outline-2 forced-colors:data-[active]:outline-[Highlight]",
                    SlotFilled = "border-[oklch(21%_0.006_285.885)]/70 dark:border-[oklch(97.807%_0.029_256.847)]/65",
                    SlotInvalid = "border-red-700 dark:border-rose-300",
                    SlotReadOnly = neutralSurface.BackgroundSubtle,
                    ReadOnlyFocusRing = "has-[input:focus-visible]:outline-2 has-[input:focus-visible]:outline-offset-4 has-[input:focus-visible]:outline-purple-500 dark:has-[input:focus-visible]:outline-purple-400 forced-colors:has-[input:focus-visible]:outline-[Highlight]",
                    Character = interaction.PointerEventsNone,
                    Caret = $"{display.Hidden} h-[1.1em] w-px bg-current animate-pulse motion-reduce:animate-none {interaction.PointerEventsNone} group-data-[active=caret]/otp-slot:block forced-colors:bg-[CanvasText]",
                    Separator = $"h-0.5 w-3 {flexbox.ShrinkNone} {rounded.Full} bg-[oklch(21%_0.006_285.885)]/35 dark:bg-[oklch(97.807%_0.029_256.847)]/35 forced-colors:bg-[CanvasText]",
                    Input = $"{positioning.Absolute} inset-0 z-20 {sizing.Full} {spacing.Margin[0]} {spacing.Padding[0]} border-0 {tokens.Transparent} {typography.Size.Base} text-transparent [-webkit-text-fill-color:transparent] caret-transparent selection:bg-transparent appearance-none outline-none cursor-text autofill:transition-[background-color] autofill:duration-[600000s] disabled:cursor-not-allowed read-only:cursor-default",
                    Hint = display.ScreenReaderOnly,
                    Disabled = $"{interaction.DisabledOpacity} {interaction.DisabledCursor}",
                    Small = $"h-10 w-9 {typography.Size.Base}",
                    Medium = $"h-12 w-11 {typography.Size.Xl}",
                    Large = $"h-14 w-12 {typography.Size.Xl2}",
                    SmallRound = $"size-10 {typography.Size.Base}",
                    MediumRound = $"size-12 {typography.Size.Xl}",
                    LargeRound = $"size-14 {typography.Size.Xl2}"
                },
                new TwRangeSliderTheme
                {
                    Handle = $"{positioning.Absolute} inset-0 {interaction.PointerEventsNone}",
                    Base = $"inset-[0_-0.625rem] w-[calc(100%+1.25rem)] {interaction.PointerEventsNone} [&::-webkit-slider-thumb]:size-5 [&::-webkit-slider-thumb]:appearance-none [&::-webkit-slider-thumb]:pointer-events-auto [&::-webkit-slider-thumb]:cursor-pointer [&::-moz-range-thumb]:size-5 [&::-moz-range-thumb]:border-0 [&::-moz-range-thumb]:pointer-events-auto [&::-moz-range-thumb]:cursor-pointer aria-readonly:[&::-webkit-slider-thumb]:pointer-events-none aria-readonly:[&::-moz-range-thumb]:pointer-events-none disabled:[&::-webkit-slider-thumb]:cursor-not-allowed disabled:[&::-moz-range-thumb]:cursor-not-allowed",
                    Fill = $"{positioning.Absolute} inset-y-0"
                },
                new TwSliderTheme
                {
                    Colors = new()
                    {
                        Primary = $"{background.Medium.Primary} {darkBackground.Medium.Primary}",
                        Accent = $"{background.Medium.Accent} {darkBackground.Medium.Accent}",
                        Success = $"{background.Medium.Success} {darkBackground.Medium.Success}",
                        Danger = $"{background.Medium.Danger} {darkBackground.Medium.Danger}",
                        Warning = $"{background.Medium.Warning} {darkBackground.Medium.Warning}",
                        Info = $"{background.Medium.Info} {darkBackground.Medium.Info}",
                        Light = $"{background.Medium.Light} {darkBackground.Medium.Light}",
                        Dark = $"{background.Dark.Dark} {darkBackground.Dark.Dark}",
                    },
                    Wrapper = $"{positioning.Relative} {display.Flex} {flexbox.Align.Center} {sizing.FullWidth} h-6 select-none",
                    Base = $"peer {positioning.Absolute} inset-0 z-20 {sizing.Full} {spacing.Margin[0]} {tokens.Transparent} appearance-none {interaction.PointerCursor} {interaction.FocusOutlineNone} focus-visible:outline-hidden touch-manipulation",
                    Track = $"{positioning.Absolute} inset-x-0 top-1/2 {overflow.Hidden} h-2 {tokens.TrackStrong} {borderWidth.Thin} {neutralSurface.BorderStrong} -translate-y-1/2 {interaction.PointerEventsNone}",
                    Fill = $"{sizing.FullHeight} forced-colors:bg-[Highlight]",
                    Thumb = $"{positioning.Absolute} top-1/2 z-10 {sizing.Icon.Md} bg-white dark:bg-gray-100 {rounded.Full} {borderWidth.Thick} -translate-x-1/2 rtl:translate-x-1/2 -translate-y-1/2 {shadows.Md} ring-1 ring-black/5 peer-hover:scale-110 peer-active:scale-95 {transition.TransformFast} {transition.EaseInOut} {interaction.PointerEventsNone}",
                    Bubble = $"{positioning.Absolute} bottom-full z-10 {spacing.MarginBottom[2]} {spacing.PaddingX[2]} {spacing.PaddingY[1]} whitespace-nowrap {typography.Size.Xs} {typography.Weight.Medium} tabular-nums {overlayTheme.Popover.Background} {neutralText.Heading} {overlayTheme.Popover.Border} {rounded.Md} -translate-x-1/2 rtl:translate-x-1/2 {shadows.Lg} opacity-0 scale-95 peer-hover:opacity-100 peer-hover:scale-100 peer-focus-visible:opacity-100 peer-focus-visible:scale-100 transition-[opacity,transform] {transition.DurationFast} {tokens.ReduceMotion} {transition.EaseInOut} {interaction.PointerEventsNone}"
                },
                new TwStepperTheme
                {
                    HorizontalList = $"hidden sm:flex sm:items-start {sizing.FullWidth}",
                    VerticalList = $"{display.Flex} {flexbox.Col} {sizing.FullWidth}",
                    Step = $"{display.Flex} {flexbox.Col} {flexbox.Align.Center} {spacing.Gap[1]} shrink-0 {typography.AlignCenter}",
                    VerticalStep = $"group {display.Flex} {spacing.Gap[3]}",
                    VerticalIndicatorColumn = $"{display.Flex} {flexbox.Col} {flexbox.Align.Center}",
                    VerticalContentColumn = $"{display.Flex} {flexbox.Col} {spacing.Gap[1]} {flexbox.Flex1} {sizing.MinWidthNone} {spacing.PaddingTop[2.5]} {spacing.PaddingBottom[8]} group-last:pb-0",
                    Connector = $"{flexbox.Flex1} h-0.5 mt-[19px] mx-1 border-t-2 {rounded.Full} {transition.ColorsSlow}",
                    VerticalConnector = $"{flexbox.Flex1} w-0 min-h-6 my-1 border-s-2 {rounded.Full} {transition.ColorsSlow}",
                    ConnectorNeutral = neutralSurface.Border,
                    Circle = $"{display.Flex} {anchor.Center} shrink-0 {sizing.Icon.Xl} {rounded.Full} {typography.Weight.Semibold} {typography.Size.Sm} {transition.ColorsFast} {interaction.FocusOutlineNone}",
                    CircleUpcoming = $"{neutralSurface.Background} {neutralText.Muted} border-2 {neutralSurface.BorderStrong}",
                    CircleDisabled = $"{interaction.DisabledOpacity} {interaction.DisabledCursor}",
                    CircleClickable = interaction.PointerCursor,
                    CircleFrame = $"{display.InlineFlex} shrink-0 {spacing.Padding[0.5]} border-2 {rounded.Full} {transition.ColorsFast}",
                    CircleFrameInactive = "border-transparent",
                    CircleUpcomingClickable = $"{tokens.RowHover} {tokens.HoverBorderStrong} {tokens.HoverText}",
                    LabelActive = typography.Weight.Semibold,
                    CircleIcon = "leading-none",
                    Label = $"{typography.Size.Sm} {typography.Weight.Medium} {neutralText.Heading}",
                    LabelUpcoming = $"{typography.Size.Sm} {typography.Weight.Medium} {neutralText.Muted}",
                    Description = $"{typography.Size.Xs} {neutralText.Subtle}",
                    Content = $"{spacing.MarginTop[4]} {spacing.Padding[4]} {borderWidth.Thin} {neutralSurface.Border} {rounded.Md}",
                    VerticalContent = spacing.PaddingTop[2],
                    MobileContainer = $"{display.Flex} sm:hidden {flexbox.Col} {spacing.Gap[1]} {sizing.FullWidth}",
                    MobileLabel = $"{typography.Size.Sm} {typography.Weight.Medium} {neutralText.Heading}",
                    MobileProgressLabel = display.ScreenReaderOnly
                },
                new TwTimelineTheme
                {
                    Root = $"@container {sizing.FullWidth} {sizing.MinWidthNone}",
                    List = $"group/timeline relative {display.Flex} {flexbox.Col} {tokens.ListReset} {sizing.FullWidth} @xl:data-[layout=horizontal]:flex-row @xl:data-[layout=horizontal]:overflow-x-auto @xl:data-[layout=horizontal]:snap-x @xl:data-[layout=horizontal]:snap-proximity @xl:data-[layout=horizontal]:pb-2 {rounded.Md} {tokens.FocusRing} {interaction.FocusOutlineNone}",
                    Item = $"group/item relative {display.Flex} {sizing.MinWidthNone} {spacing.Gap[3]} group-data-[size=sm]/timeline:gap-2 group-data-[size=lg]/timeline:gap-4 @xl:group-data-[layout=center]/timeline:grid @xl:group-data-[layout=center]/timeline:grid-cols-[minmax(0,1fr)_auto_minmax(0,1fr)] @xl:group-data-[layout=end]/timeline:flex-row-reverse @xl:group-data-[layout=horizontal]/timeline:flex-col @xl:group-data-[layout=horizontal]/timeline:flex-1 @xl:group-data-[layout=horizontal]/timeline:min-w-44 @xl:group-data-[layout=horizontal]/timeline:snap-start",
                    Opposite = $"{display.Hidden} {sizing.MinWidthNone} {typography.WrapBreakWord} {spacing.PaddingTop[1.5]} group-data-[size=sm]/timeline:pt-0.5 group-data-[size=lg]/timeline:pt-2 @xl:group-data-[layout=center]/timeline:block @xl:group-data-[layout=center]/timeline:col-start-1 @xl:group-data-[layout=center]/timeline:row-start-1 @xl:group-data-[layout=center]/timeline:text-end @xl:group-data-alternate/timeline:group-even/item:col-start-3 @xl:group-data-alternate/timeline:group-even/item:text-start",
                    Rail = $"{display.Flex} {flexbox.Col} {flexbox.Align.Center} {flexbox.ShrinkNone} {interaction.PointerEventsNone} @xl:group-data-[layout=center]/timeline:col-start-2 @xl:group-data-[layout=center]/timeline:row-start-1 @xl:group-data-[layout=horizontal]/timeline:flex-row @xl:group-data-[layout=horizontal]/timeline:w-full",
                    IconFrame = $"{display.Flex} {flexbox.ShrinkNone} {rounded.Full} group-aria-[current=step]/item:outline-2 group-aria-[current=step]/item:outline-offset-2 group-aria-[current=step]/item:outline-current/40",
                    Icon = $"relative {display.Flex} {anchor.Center} {rounded.Full} {sizing.Icon.Xl} {typography.Size.Sm} group-data-[size=sm]/timeline:size-6 group-data-[size=sm]/timeline:text-xs group-data-[size=lg]/timeline:size-10 group-data-[size=lg]/timeline:text-base leading-none data-[status=skipped]:border-dashed {transition.ColorsFast}",
                    IconOutline = $"{borderWidth.Thick} {neutralSurface.Background}",
                    Glyph = "leading-none data-[glyph=dot]:size-2 data-[glyph=dot]:rounded-full data-[glyph=dot]:bg-current group-data-[size=sm]/timeline:data-[glyph=dot]:size-1.5 group-data-[size=lg]/timeline:data-[glyph=dot]:size-2.5 group-aria-busy/item:motion-safe:animate-spin",
                    Dot = $"{rounded.Full} size-2.5 group-data-[size=sm]/timeline:size-2 group-data-[size=lg]/timeline:size-3 group-aria-busy/item:motion-safe:animate-pulse",
                    Connector = $"{flexbox.Flex1} {rounded.Full} w-0 min-h-4 border-s-2 {spacing.Margin[1.5]} group-data-[fit=connected]/timeline:m-0 data-[line=dashed]:border-dashed data-[line=dotted]:border-dotted group-last/item:hidden @xl:group-data-[layout=horizontal]/timeline:h-0 @xl:group-data-[layout=horizontal]/timeline:w-auto @xl:group-data-[layout=horizontal]/timeline:min-h-0 @xl:group-data-[layout=horizontal]/timeline:min-w-4 @xl:group-data-[layout=horizontal]/timeline:border-s-0 @xl:group-data-[layout=horizontal]/timeline:border-t-2 {transition.ColorsSlow}",
                    Body = $"{display.Flex} {flexbox.Col} {flexbox.Flex1} {sizing.MinWidthNone} {typography.WrapBreakWord} {typography.Size.Sm} {neutralText.Secondary} {spacing.PaddingTop[1.5]} {spacing.PaddingBottom[8]} group-data-[size=sm]/timeline:pt-0.5 group-data-[size=sm]/timeline:pb-5 group-data-[size=lg]/timeline:pt-2 group-data-[size=lg]/timeline:pb-10 group-last/item:pb-0! @xl:group-data-[layout=center]/timeline:col-start-3 @xl:group-data-[layout=center]/timeline:row-start-1 @xl:group-data-alternate/timeline:group-even/item:col-start-1 @xl:group-data-alternate/timeline:group-even/item:items-end @xl:group-data-alternate/timeline:group-even/item:text-end @xl:group-data-[layout=end]/timeline:items-end @xl:group-data-[layout=end]/timeline:text-end @xl:group-data-[layout=horizontal]/timeline:pt-0! @xl:group-data-[layout=horizontal]/timeline:pb-0! @xl:group-data-[layout=horizontal]/timeline:pe-4",
                    Time = $"{typography.Size.Xs} {neutralText.Muted} tabular-nums",
                    InlineTime = "@xl:group-data-[layout=center]/timeline:hidden",
                    Title = $"{spacing.Margin[0]} {typography.Size.Sm} {typography.Weight.Medium} {neutralText.Heading} group-data-[size=lg]/timeline:text-base",
                    Description = $"{spacing.MarginTop[1]} {neutralText.Muted} group-data-[size=sm]/timeline:text-xs",
                    Content = $"{spacing.MarginTop[2]} {sizing.MinWidthNone}",
                    Toggle = $"group/toggle {display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[2]} {sizing.MaxWidth.Full} min-h-6 pointer-coarse:min-h-11 -mx-1 {spacing.PaddingX[1]} [text-align:inherit] {typography.Weight.Medium} {rounded.Md} {interaction.PointerCursor} {tokens.RowHover} {tokens.FocusRing} {interaction.FocusOutlineNone} {transition.ColorsFast} touch-manipulation",
                    ToggleIcon = $"{flexbox.ShrinkNone} group-aria-expanded/toggle:rotate-180 {transition.TransformFast}",
                    Empty = $"{tokens.ListReset} {sizing.FullWidth}"
                },
                new TwSwitchTheme
                {
                    Colors = new()
                    {
                        Primary = "peer-checked:bg-purple-600 dark:peer-checked:bg-purple-500",
                        Accent = "peer-checked:bg-fuchsia-600 dark:peer-checked:bg-fuchsia-500",
                        Success = "peer-checked:bg-green-600 dark:peer-checked:bg-green-500",
                        Danger = "peer-checked:bg-red-600 dark:peer-checked:bg-red-500",
                        Warning = "peer-checked:bg-yellow-600 dark:peer-checked:bg-yellow-500",
                        Info = "peer-checked:bg-blue-600 dark:peer-checked:bg-blue-500",
                        Light = "peer-[:not(:checked)]:bg-white/25 peer-checked:bg-[oklch(80%_0.01_258)]",
                        Dark = "peer-[:not(:checked)]:bg-neutral-300 peer-checked:bg-gray-900",
                    },
                    Switch = $"{positioning.Absolute} top-1/2 h-5 -translate-y-1/2 start-0.5 end-[calc(100%-1.375rem)] peer-checked:start-[calc(100%-1.375rem)] peer-checked:end-0.5 peer-[:not(:checked):active:not(:disabled):not([aria-readonly])]:end-[calc(100%-1.75rem)] peer-[:checked:active:not(:disabled):not([aria-readonly])]:start-[calc(100%-1.75rem)] bg-white {rounded.Full} shadow-[0_0_1px_rgb(0_0_0/0.3),0_1px_2px_rgb(0_0_0/0.15),0_3px_8px_-2px_rgb(0_0_0/0.2)] forced-colors:bg-[ButtonText] transition-[inset-inline-start,inset-inline-end] duration-300 ease-[cubic-bezier(0.3,1.4,0.5,1)] [transition-delay:0ms,80ms] peer-checked:[transition-delay:80ms,0ms] {tokens.ReduceMotion}",
                    Track = $"{positioning.Absolute} inset-0 bg-[oklch(88%_0_0)] dark:bg-[oklch(34%_0.018_253)] {rounded.Full} {tokens.HairlineRing} {borderWidth.Thin} {neutralSurface.BorderStrong} forced-colors:peer-checked:bg-[Highlight] peer-disabled:opacity-40 transition-[background-color,opacity] {transition.DurationFast} {tokens.ReduceMotion} {transition.EaseInOut} peer-disabled:pointer-events-none",
                    WrapperSize = "w-10 h-6",
                    Base = "peer sr-only",
                    LabelBase = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[2]} {tokens.InputLabelText} select-none",
                    LabelInteractiveCursor = interaction.PointerCursor,
                    LabelNonInteractiveCursor = interaction.PointerEventsNone,
                    LabelDisabled = interaction.DisabledOpacity
                },
                new TwToggleTheme
                {
                    Colors = new()
                    {
                        Primary = "bg-purple-100 text-purple-800 dark:bg-purple-500/25 dark:text-purple-100",
                        Accent = "bg-fuchsia-100 text-fuchsia-800 dark:bg-fuchsia-500/25 dark:text-fuchsia-100",
                        Success = "bg-green-100 text-green-800 dark:bg-green-500/25 dark:text-green-100",
                        Danger = "bg-red-100 text-red-800 dark:bg-red-500/25 dark:text-red-100",
                        Warning = "bg-yellow-100 text-yellow-900 dark:bg-yellow-500/25 dark:text-yellow-100",
                        Info = "bg-blue-100 text-blue-800 dark:bg-blue-500/25 dark:text-blue-100",
                        Light = $"bg-white {text.Medium.Dark}",
                        Dark = $"{background.Dark.Dark} {text.Medium.Light} dark:bg-gray-950",
                    },
                    Base = $"{display.InlineFlex} {anchor.Center} {spacing.Gap[2]} {flexbox.ShrinkNone} {typography.Weight.Medium} whitespace-nowrap select-none {transition.ColorsFast} {interaction.FocusOutlineNone} touch-manipulation forced-colors:border forced-colors:border-[ButtonBorder]",
                    Sm = $"h-8 min-w-8 {spacing.PaddingX[2]} {typography.Size.Xs}",
                    Md = $"h-9 min-w-9 {spacing.PaddingX[2.5]} {typography.Size.Sm}",
                    Lg = $"h-10 min-w-10 {spacing.PaddingX[3]} {typography.Size.Sm}",
                    IconSm = $"{typography.Size.Sm} leading-none",
                    IconMd = $"{typography.Size.Base} leading-none",
                    IconLg = $"{typography.Size.Lg} leading-none",
                    Unpressed = $"{tokens.Transparent} {neutralText.Secondary}",
                    Hover = $"{tokens.HoverFill} {tokens.HoverText}",
                    Pressed = $"{tokens.TrackStrong} {neutralText.Heading}",
                    GroupPressed = $"{tokens.RaisedSurface} {neutralText.Heading} {shadows.Sm} {tokens.HairlineRing}",
                    PressedForcedColors = "forced-colors:bg-[Highlight] forced-colors:text-[HighlightText]",
                    Outlined = $"{borderWidth.Thin} {neutralSurface.BorderStrong}",
                    Disabled = interaction.DisabledOpacity,
                    GroupBase = $"{display.InlineFlex} max-w-full {spacing.Gap[1]} {spacing.Padding[1]}",
                    GroupHorizontal = $"{flexbox.Row} {flexbox.Wrap}",
                    GroupVertical = flexbox.Col,
                    GroupText = $"{tokens.Track} {borderWidth.Thin} {neutralSurface.Border}",
                    GroupOutlined = $"{borderWidth.Thin} {neutralSurface.BorderStrong}"
                },
                new TwSpinnerTheme
                {
                    Colors = new()
                    {
                        Primary = "border-t-purple-600 dark:border-t-purple-500",
                        Accent = "border-t-fuchsia-600 dark:border-t-fuchsia-500",
                        Success = "border-t-green-600 dark:border-t-green-500",
                        Danger = "border-t-red-600 dark:border-t-red-500",
                        Warning = "border-t-yellow-500 dark:border-t-yellow-500",
                        Info = "border-t-blue-600 dark:border-t-blue-500",
                        Light = "border-t-white",
                        Dark = "border-t-gray-900",
                    },
                    Wrapper = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[2]}",
                    Base = $"{display.InlineBlock} {rounded.Full} animate-spin motion-reduce:[animation-duration:3s]",
                    Track = neutralSurface.Border,
                    LightTrack = "border-white/25",
                    DarkTrack = "border-gray-900/15",
                    Small = $"{sizing.Icon.Md} border-3",
                    Medium = $"{sizing.Icon.Xl} border-5",
                    Large = "size-12 border-5",
                    Label = $"{typography.Size.Sm} {neutralText.Muted}"
                },
                new TwTimePickerTheme
                {
                    PickerRoot = positioning.Relative,
                    IconWrapper = $"{positioning.Absolute} {inset.Top} {inset.Start} {display.Flex} {anchor.Center} w-10 {spacing.PaddingStart[2]} {interaction.PointerCursor}",
                    IconGlyph = $"{sizing.Icon.Md} {neutralText.Subtle}",
                    TextfieldPadding = $"{spacing.PaddingStart[10]} pe-3",
                    NativeInputAppearance = "appearance-none !flex items-center [&::-webkit-date-and-time-value]:min-h-0 [&::-webkit-date-and-time-value]:text-start [&::-webkit-datetime-edit]:p-0",
                    PanelWrapper = $"{positioning.Absolute} top-full start-0 z-120 {spacing.MarginTop[2]}",
                    RangeStageTabsContainer = $"{display.Flex} {spacing.Gap[1]} {spacing.Padding[1]} {tokens.Track} {spacing.MarginBottom[2]}",
                    RangeStageTabInactive = neutralText.Subtle,
                    StageTabBase = $"{flexbox.Flex1} {spacing.PaddingY[1.5]} {typography.Size.Sm} {typography.Weight.Medium} {typography.AlignCenter} {interaction.PointerCursor} {transition.ColorsFast} {tokens.FocusRing} {interaction.FocusOutlineNone}",
                    StageTabActive = $"{tokens.RaisedSurface} {neutralText.Heading} {shadows.Sm}",
                    StageTabHover = tokens.HoverText,
                    BodySurface = $"{spacing.Padding[4]} {typography.AlignCenter} {typography.Weight.Medium} {neutralText.Heading}",
                    BodyRoot = "",
                    BodyInner = $"{spacing.Padding[2]} {typography.AlignCenter} {typography.Weight.Medium} {neutralText.Heading}",
                    ContentRow = $"{display.Flex} {flexbox.Align.Start} {flexbox.Justify.Center} {spacing.Gap[2]}",
                    Column = $"{display.Flex} {flexbox.Col} {flexbox.Align.Center} {spacing.Gap[1.5]}",
                    ColumnLabel = $"{typography.Size.Xs} {typography.Weight.Medium} {neutralText.Subtle}",
                    Spinner = $"{display.Flex} {flexbox.Col} {flexbox.Align.Center} w-16 {spacing.PaddingY[1]} {transition.ColorsFast}",
                    StepButton = $"{display.InlineFlex} size-8 {anchor.Center} {neutralText.Subtle} {tokens.HoverFill} {tokens.HoverText} {transition.ColorsFast} {interaction.PointerCursor}",
                    NumberWrapper = $"{display.Flex} {flexbox.Align.Center} {flexbox.Justify.Center}",
                    NumberInput = $"w-12 bg-transparent {spacing.PaddingY[0.5]} {typography.AlignCenter} {typography.Size.Xl2} {typography.Weight.Semibold} tabular-nums {neutralText.Heading} {interaction.FocusOutlineNone}",
                    Separator = $"self-center {spacing.MarginTop[5]} {typography.Size.Xl2} {typography.Weight.Semibold} {neutralText.Subtle}",
                    // Lined up with the boxes, below the column labels.
                    AmPmWrapper = $"{display.Flex} {flexbox.Col} {spacing.Gap[1]} {spacing.MarginStart[2]} {spacing.MarginTop[6]} {spacing.Padding[1]} {tokens.Track}",
                    AmPmButtonClass = $"min-w-12 {spacing.PaddingX[3]} {spacing.PaddingY[2]} {typography.Size.Sm} {typography.Weight.Semibold} {interaction.PointerCursor} {transition.ColorsFast} {interaction.FocusOutlineNone}",
                    AmPmOptionActive = "bg-purple-600 text-white shadow-sm dark:bg-purple-500 forced-colors:bg-[Highlight] forced-colors:text-[HighlightText]",
                    AmPmOptionInactive = $"{neutralText.Secondary} {tokens.HoverFill} {tokens.HoverText}",
                    Actions = $"{display.Grid} grid-cols-2 {spacing.Gap[2]} {spacing.MarginTop[3]}",
                    ActionButton = "w-full justify-center"
                },
                new TwTableTheme
                {
                    Wrapper = $"{positioning.Relative} overflow-auto focus-visible:outline-2 focus-visible:-outline-offset-2 focus-visible:outline-purple-600 dark:focus-visible:outline-purple-300",
                    ContainerClip = overflow.Hidden,
                    Base = $"{sizing.FullWidth} {typography.Size.Sm} text-start {neutralText.Heading}",
                    FixedLayout = "table-fixed",
                    Bordered = $"{borderWidth.Thin} {neutralSurface.Border}",
                    Header = $"{typography.Size.Sm} {typography.Weight.Semibold} {neutralText.Secondary} {neutralSurface.BackgroundSubtle} border-b {neutralSurface.Border}",
                    StickyHeader = $"{positioning.Sticky} top-0 z-10",
                    Body = neutralSurface.Background,
                    BodyStriped = "[&>tr:nth-child(even)]:bg-[oklch(98%_0_0)] [&>tr:nth-child(even)]:dark:bg-[oklch(23.26%_0.014_253.1)]",
                    BodyHoverable = "[&>tr:hover]:!bg-[oklch(95%_0_0)] [&>tr:hover]:dark:!bg-[oklch(21.15%_0.012_254.09)] [&>tr]:transition-colors [&>tr]:duration-200 [&>tr]:motion-reduce:transition-none",
                    RowDivider = "divide-y divide-[oklch(94%_0_0)] dark:divide-[oklch(34%_0.012_254.09)]",
                    Footer = $"border-t {neutralSurface.Border}",
                    SearchColumn = "md:w-1/2",
                    SortIcon = $"{typography.Size.Sm} {neutralText.Subtle} {tokens.HoverText}",
                    HeaderCellPadding = $"{spacing.PaddingX[4]} {spacing.PaddingY[2.5]}",
                    BodyCellPadding = $"{spacing.PaddingX[4]} {spacing.PaddingY[2.5]} {typography.WrapBreakWord}",
                    EmptyState = $"{spacing.PaddingY[8]} {typography.AlignCenter} {neutralText.Muted}",
                    ResizeHandle = $"{positioning.Absolute} z-20 flex w-3 -translate-x-1/2 justify-center cursor-col-resize touch-none select-none before:block before:h-full before:w-px before:bg-gray-300 dark:before:bg-gray-600 hover:before:w-0.5 hover:before:bg-purple-500 active:before:bg-purple-600 dark:hover:before:bg-purple-400 focus-visible:outline-none focus-visible:before:w-0.5 focus-visible:before:bg-purple-600 dark:focus-visible:before:bg-purple-300",
                    GroupByColumn = "w-full sm:w-56",
                    GroupRow = $"{neutralSurface.BackgroundSubtle} {neutralText.Heading}",
                    GroupToggle = $"{display.InlineFlex} {flexbox.Align.Center} {spacing.Gap[1]} {rounded.Md} -mx-1 {spacing.PaddingX[1]} {typography.Weight.Semibold} {interaction.PointerCursor} focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-purple-600 dark:focus-visible:outline-purple-300",
                    GroupCount = $"{typography.Weight.Medium} {neutralText.Muted}",
                    LoadingCell = $"{spacing.PaddingY[2.5]} {typography.AlignCenter} {neutralText.Muted}",
                    ActionsCell = "w-px whitespace-nowrap",
                    EditingRow = "!bg-purple-50 dark:!bg-purple-500/10",
                    FilterPanel = $"z-50 w-72 max-w-[calc(100vw-1rem)] {rounded.Lg} {borderWidth.Thin} {neutralSurface.Border} {neutralSurface.Background} shadow-lg {spacing.Padding[3]} {interaction.FocusOutlineNone}",
                    FilterHeading = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[1]} {spacing.MarginBottom[3]} {typography.Size.Sm} {typography.Weight.Semibold} {neutralText.Heading}",
                    FilterActions = $"{display.Grid} grid-cols-2 {spacing.Gap[2]} {spacing.MarginTop[1]} {spacing.PaddingTop[3]} border-t {neutralSurface.Border}"
                },
                new TwToastTheme
                {
                    Colors = new()
                    {
                        Primary = $"{background.Light.Primary} {darkBackground.Light.Primary} {text.Dark.Primary} {borderWidth.AccentEdge} {borderColors.Primary}",
                        Accent = $"{background.Light.Accent} {darkBackground.Light.Accent} {text.Dark.Accent} {borderWidth.AccentEdge} {borderColors.Accent}",
                        Success = $"{background.Light.Success} {darkBackground.Light.Success} {text.Dark.Success} {borderWidth.AccentEdge} {borderColors.Success}",
                        Danger = $"{background.Light.Danger} {darkBackground.Light.Danger} {text.Dark.Danger} {borderWidth.AccentEdge} {borderColors.Danger}",
                        Warning = $"{background.Light.Warning} {darkBackground.Light.Warning} {text.Dark.Warning} {borderWidth.AccentEdge} {borderColors.Warning}",
                        Info = $"{background.Light.Info} {darkBackground.Light.Info} {text.Dark.Info} {borderWidth.AccentEdge} {borderColors.Info}",
                        Light = $"{background.Light.Light} {darkBackground.Light.Light} {text.Dark.Dark} {borderWidth.AccentEdge} {borderColors.Light}",
                        Dark = $"{background.Dark.Dark} {text.Light.Light} {borderWidth.AccentEdge} {borderColors.Dark}"
                    },
                    HeaderClasses = $"{display.Flex} {flexbox.Col} {flexbox.Flex1} {spacing.Gap[2]} {sizing.MinWidthNone}",
                    IconContainer = flexbox.ShrinkNone,
                    Title = $"{typography.Weight.Semibold} {typography.Size.Sm} {typography.WrapBreakWord}",
                    Message = $"{typography.Size.Sm} {typography.WrapBreakWord}",
                    Container = $"{positioning.Fixed} bottom-0 end-4 z-140 {display.Flex} {flexbox.Col} {spacing.Gap[2]} max-w-md {spacing.Padding[4]}",
                    Toast = $"{display.Flex} {flexbox.Align.Start} {spacing.Gap[2]} {spacing.Padding[4]} {shadows.Lg} {transition.ColorsFast} {transition.EaseInOut}",
                    ToastWidth = "w-[300px] max-w-full",
                    Timestamp = $"{typography.Size.Xs} opacity-70",
                    CloseButton = $"{flexbox.ShrinkNone} {spacing.Padding[1]} {tokens.HoverFill} {rounded.Full} {tokens.FocusRingCurrent} {transition.ColorsFast} {interaction.FocusOutlineNone}"
                },
                new TwCalendarTheme
                {
                    Container = $"{display.Flex} {flexbox.Col} {sizing.FullWidth} {spacing.Gap[3]}",
                    Header = $"{display.Flex} {flexbox.Align.Center} {flexbox.Justify.Between} {flexbox.Wrap} {spacing.Gap[3]} {spacing.PaddingBottom[4]} border-b {neutralSurface.Border}",
                    HeaderDateGroup = $"{display.Flex} {flexbox.Col} {spacing.Gap[1]}",
                    HeaderTitleRow = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[2]}",
                    HeaderTitle = $"{typography.Size.Lg} {typography.Weight.Semibold} {neutralText.Heading}",
                    HeaderSubtitle = $"{typography.Size.Xs} {neutralText.Muted}",
                    NavButton = $"{display.Flex} {anchor.Center} size-8 {rounded.Full} {neutralSurface.Hover} {tokens.FocusRing} {interaction.FocusOutlineNone} {transition.ColorsFast}",
                    ViewButtonActive = $"{background.Lightest.Primary} {darkBackground.Dark.Primary}",
                    AddButton = "shrink-0",
                    SearchButton = neutralText.Subtle,
                    ScrollContainer = "overflow-y-auto",
                    TimeGutter = $"{positioning.Relative} {display.Flex} {flexbox.Col} {flexbox.ShrinkNone} w-10 sm:w-16 text-end {spacing.Padding[1]}",
                    TimeGutterLabel = $"{typography.Size.Xxs} sm:text-xs {neutralText.Subtle} -translate-y-2",
                    NowIndicatorLabel = $"{positioning.Absolute} end-1 sm:end-2 -translate-y-1/2 {typography.Size.Xxs} sm:text-xs {typography.Weight.Semibold} {text.Medium.Primary} {darkText.Light.Primary} {neutralSurface.Background} {spacing.PaddingX[1]} {rounded.Sm} {interaction.PointerEventsNone}",
                    NowIndicatorLine = $"{positioning.Absolute} inset-x-0 border-t-2 {borderColors.Primary} {interaction.PointerEventsNone} z-10",
                    NowIndicatorDot = $"{positioning.Absolute} -translate-x-1/2 rtl:translate-x-1/2 -translate-y-1/2 size-2.5 {rounded.Full} {background.Medium.Primary} {interaction.PointerEventsNone} z-10",
                    SlotRow = $"h-12 border-t {neutralSurface.BorderSubtle}",
                    SlotRowHover = $"{neutralSurface.Hover} {interaction.PointerCursor}",
                    DayColumnHeader = $"{sizing.MinWidthNone} {typography.Size.Xs} {typography.Weight.Semibold} {typography.AlignCenter} {neutralText.Secondary} {spacing.PaddingY[2]} border-b {neutralSurface.Border} {tokens.FocusRingInset} {interaction.FocusOutlineNone}",
                    DayColumnHeaderLabel = "sr-only sm:not-sr-only",
                    DayColumnHeaderCompact = $"{spacing.Gap[0.5]} sm:hidden",
                    DayColumnHeaderWeekday = $"{typography.Size.Xxs} {typography.Weight.Medium} {textTransform.Uppercase} {neutralText.Subtle}",
                    DayColumnHeaderDayNumber = $"{display.Flex} {anchor.Center} size-7 {rounded.Full} {typography.Size.Sm} {neutralText.Heading}",
                    DayColumnHeaderDayNumberToday = $"{background.Medium.Primary} {text.Medium.Light}",
                    DayColumnDivider = $"border-s {neutralSurface.BorderSubtle}",
                    EventChip = $"{positioning.Absolute} {overflow.Hidden} {rounded.Sm} {display.Flex} {flexbox.Col} {flexbox.Align.Start} text-start {borderWidth.AccentEdge} {borderColors.Primary} {background.Lightest.Primary} {darkBackground.Dark.Primary} {text.Dark.Primary} {darkText.Light.Primary} {spacing.Padding[1]} {interaction.PointerCursor} {tokens.FocusRing} {interaction.FocusOutlineNone} {transition.ColorsFast}",
                    EventChipTitle = $"{typography.Size.Xs} {typography.Weight.Semibold} {typography.WrapBreakWord}",
                    EventChipTime = $"{typography.Size.Xs} opacity-75",
                    EventChipCompact = "max-sm:border-s-2 max-sm:px-0.5",
                    EventChipTitleCompact = "max-sm:text-[10px] max-sm:leading-tight",
                    EventChipTimeCompact = "max-sm:hidden",
                    EventChipReadOnly = $"{interaction.ReadonlyCursor} opacity-90",
                    EventChipDraggable = "cursor-grab active:cursor-grabbing",
                    DropPlaceholder = $"{overflow.Hidden} {rounded.Sm} border-2 border-dashed {borderColors.Primary} {background.Lightest.Primary} {darkBackground.Dark.Primary} {text.Dark.Primary} {darkText.Light.Primary} {typography.Size.Xs} opacity-70 z-10",
                    TodayHighlight = $"animate-pulse motion-reduce:animate-none [animation-iteration-count:1] {background.Light.Primary} dark:bg-purple-500/50",
                    AllDayRow = $"border-b {neutralSurface.Border}",
                    AllDayLabel = $"{flexbox.ShrinkNone} w-10 sm:w-16 {spacing.Padding[1]} text-end {typography.Size.Xxs} sm:text-xs {neutralText.Subtle}",
                    AllDayGrid = $"{spacing.GapY[1]} {spacing.PaddingY[1]}",
                    AllDayChipInset = "mx-0.5",
                    SegmentSpan = $"{positioning.Relative} z-10",
                    SegmentContinuesBefore = "rounded-s-none",
                    SegmentContinuesAfter = "rounded-e-none",
                    SegmentSpacer = $"h-5 {flexbox.ShrinkNone}",
                    MonthGrid = $"{sizing.FullWidth} border-collapse table-fixed",
                    MonthCell = $"align-top {spacing.Padding[1]} max-sm:p-0.5 border {neutralSurface.BorderSubtle} h-24",
                    MonthCellPrevNext = $"{neutralSurface.BackgroundSubtle} {neutralText.Subtle}",
                    MonthDayNumber = $"{display.Block} {sizing.FullWidth} text-start {typography.Size.Xs} {typography.Weight.Medium} {neutralText.Heading}",
                    MonthEventList = $"{display.Flex} {flexbox.Col} {spacing.Gap[1]} {spacing.MarginTop[1]}",
                    MonthEventRow = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[1]} {sizing.FullWidth} {overflow.Hidden} {rounded.Sm} text-start max-sm:border-s-2 max-sm:px-0.5 {borderWidth.AccentEdge} {borderColors.Primary} {background.Lightest.Primary} {darkBackground.Dark.Primary} {text.Dark.Primary} {darkText.Light.Primary} {spacing.PaddingX[1.5]} {spacing.PaddingY[0.5]} {interaction.PointerCursor} {tokens.FocusRing} {interaction.FocusOutlineNone} {transition.ColorsFast}",
                    MonthEventName = $"{typography.Size.Xs} max-sm:text-[10px] {typography.Weight.Semibold} truncate max-sm:text-clip",
                    MonthEventTime = $"{typography.Size.Xs} opacity-75 {flexbox.ShrinkNone} max-sm:hidden",
                    MonthOverflowLabel = $"{typography.Size.Xs} max-sm:text-[10px] text-start whitespace-nowrap {neutralText.Subtle} {interaction.PointerCursor}",
                    EventDialogFields = $"{display.Flex} {flexbox.Col} {spacing.Gap[4]} -mt-3",
                    EventDialogActions = $"{display.Flex} {flexbox.Justify.End} {spacing.Gap[2]} {spacing.MarginTop[4]}",
                    EventDialogAccent = $"h-1 {sizing.FullWidth} {rounded.Full} {background.Medium.Primary}",
                    EventDialogDateRow = $"{display.Grid} grid-cols-1 sm:grid-cols-2 {spacing.Gap[4]}",
                    EventDialogSummary = $"{display.Flex} {flexbox.Align.Center} {spacing.Gap[3]} {rounded.Md} {borderWidth.AccentEdge} {borderColors.Primary} {background.Lightest.Primary} {darkBackground.Dark.Primary} {neutralText.Heading} {spacing.Padding[3]} {typography.Size.Sm}",
                    EventDialogSummaryIcon = $"{flexbox.ShrinkNone} {text.Medium.Primary} {darkText.Light.Primary}",
                    EventDialogReadOnlyField = $"{display.Flex} {flexbox.Col} {spacing.Gap[1]}",
                    EventDialogReadOnlyLabel = $"{typography.Size.Xs} font-normal tracking-wide {neutralText.Muted}",
                    EventDialogReadOnlyValue = $"{typography.Size.Base} {neutralText.Heading} whitespace-pre-line"
                }
            ]
        };
    }
    #endregion

    public static TwBlazorTheme DefaultTheme { get; internal set; } = CreateDefaultTheme();
}

internal static class ThemeUpdateHandler
{
    internal static void UpdateApplication(Type[]? _) => Theme.DefaultTheme = Theme.CreateDefaultTheme();
}
