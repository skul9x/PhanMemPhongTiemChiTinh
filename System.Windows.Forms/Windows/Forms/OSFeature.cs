using System;

namespace System.Windows.Forms
{
	/// <summary>Provides operating-system specific feature queries.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000312 RID: 786
	public class OSFeature : FeatureSupport
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.OSFeature" /> class. </summary>
		// Token: 0x06003218 RID: 12824 RVA: 0x000E161E File Offset: 0x000DF81E
		protected OSFeature()
		{
		}

		/// <summary>Gets a static instance of the <see cref="T:System.Windows.Forms.OSFeature" /> class to use for feature queries. This property is read-only. </summary>
		/// <returns>An <see cref="T:System.Windows.Forms.OSFeature" />.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06003219 RID: 12825 RVA: 0x000E1626 File Offset: 0x000DF826
		public static OSFeature Feature
		{
			get
			{
				if (OSFeature.feature == null)
				{
					OSFeature.feature = new OSFeature();
				}
				return OSFeature.feature;
			}
		}

		/// <summary>Retrieves the version of the specified feature currently available on the system. </summary>
		/// <returns>A <see cref="T:System.Version" /> representing the version of the specified operating system feature currently available on the system; or null if the feature cannot be found.</returns>
		/// <param name="feature">The feature whose version is requested, either <see cref="F:System.Windows.Forms.OSFeature.LayeredWindows" /> or <see cref="F:System.Windows.Forms.OSFeature.Themes" />.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600321A RID: 12826 RVA: 0x000E1640 File Offset: 0x000DF840
		public override Version GetVersionPresent(object feature)
		{
			Version result = null;
			if (feature == OSFeature.LayeredWindows)
			{
				if (Environment.OSVersion.Platform == PlatformID.Win32NT && Environment.OSVersion.Version.CompareTo(new Version(5, 0, 0, 0)) >= 0)
				{
					result = new Version(0, 0, 0, 0);
				}
			}
			else if (feature == OSFeature.Themes)
			{
				if (!OSFeature.themeSupportTested)
				{
					try
					{
						SafeNativeMethods.IsAppThemed();
						OSFeature.themeSupport = true;
					}
					catch
					{
						OSFeature.themeSupport = false;
					}
					OSFeature.themeSupportTested = true;
				}
				if (OSFeature.themeSupport)
				{
					result = new Version(0, 0, 0, 0);
				}
			}
			return result;
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600321B RID: 12827 RVA: 0x000E16DC File Offset: 0x000DF8DC
		internal bool OnXp
		{
			get
			{
				bool result = false;
				if (Environment.OSVersion.Platform == PlatformID.Win32NT)
				{
					result = (Environment.OSVersion.Version.CompareTo(new Version(5, 1, 0, 0)) >= 0);
				}
				return result;
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x0600321C RID: 12828 RVA: 0x000E1718 File Offset: 0x000DF918
		internal bool OnWin2k
		{
			get
			{
				bool result = false;
				if (Environment.OSVersion.Platform == PlatformID.Win32NT)
				{
					result = (Environment.OSVersion.Version.CompareTo(new Version(5, 0, 0, 0)) >= 0);
				}
				return result;
			}
		}

		/// <summary>Retrieves a value indicating whether the operating system supports the specified feature or metric. </summary>
		/// <returns>true if the feature is available on the system; otherwise, false.</returns>
		/// <param name="enumVal">A <see cref="T:System.Windows.Forms.SystemParameter" /> representing the feature to search for.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600321D RID: 12829 RVA: 0x000E1754 File Offset: 0x000DF954
		public static bool IsPresent(SystemParameter enumVal)
		{
			switch (enumVal)
			{
			case SystemParameter.DropShadow:
				return OSFeature.Feature.OnXp;
			case SystemParameter.FlatMenu:
				return OSFeature.Feature.OnXp;
			case SystemParameter.FontSmoothingContrastMetric:
				return OSFeature.Feature.OnXp;
			case SystemParameter.FontSmoothingTypeMetric:
				return OSFeature.Feature.OnXp;
			case SystemParameter.MenuFadeEnabled:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.SelectionFade:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.ToolTipAnimationMetric:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.UIEffects:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.CaretWidthMetric:
				return OSFeature.Feature.OnWin2k;
			case SystemParameter.VerticalFocusThicknessMetric:
				return OSFeature.Feature.OnXp;
			case SystemParameter.HorizontalFocusThicknessMetric:
				return OSFeature.Feature.OnXp;
			default:
				return false;
			}
		}

		/// <summary>Represents the layered, top-level windows feature. This field is read-only. </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04001E58 RID: 7768
		public static readonly object LayeredWindows = new object();

		/// <summary>Represents the operating system themes feature. This field is read-only.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x04001E59 RID: 7769
		public static readonly object Themes = new object();

		// Token: 0x04001E5A RID: 7770
		private static OSFeature feature = null;

		// Token: 0x04001E5B RID: 7771
		private static bool themeSupportTested = false;

		// Token: 0x04001E5C RID: 7772
		private static bool themeSupport = false;
	}
}
