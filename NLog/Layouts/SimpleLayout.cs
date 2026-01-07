using System;
using System.Collections.ObjectModel;
using System.Text;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.LayoutRenderers;

namespace NLog.Layouts
{
	/// <summary>
	/// Represents a string with embedded placeholders that can render contextual information.
	/// </summary>
	/// <remarks>
	/// This layout is not meant to be used explicitly. Instead you can just use a string containing layout 
	/// renderers everywhere the layout is required.
	/// </remarks>
	// Token: 0x020000DC RID: 220
	[Layout("SimpleLayout")]
	[AppDomainFixedOutput]
	[ThreadAgnostic]
	public class SimpleLayout : Layout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Layouts.SimpleLayout" /> class.
		/// </summary>
		// Token: 0x06000512 RID: 1298 RVA: 0x0000E1BD File Offset: 0x0000C3BD
		public SimpleLayout() : this(string.Empty)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Layouts.SimpleLayout" /> class.
		/// </summary>
		/// <param name="txt">The layout string to parse.</param>
		// Token: 0x06000513 RID: 1299 RVA: 0x0000E1CA File Offset: 0x0000C3CA
		public SimpleLayout(string txt) : this(txt, ConfigurationItemFactory.Default)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Layouts.SimpleLayout" /> class.
		/// </summary>
		/// <param name="txt">The layout string to parse.</param>
		/// <param name="configurationItemFactory">The NLog factories to use when creating references to layout renderers.</param>
		// Token: 0x06000514 RID: 1300 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
		public SimpleLayout(string txt, ConfigurationItemFactory configurationItemFactory)
		{
			this.configurationItemFactory = configurationItemFactory;
			this.Text = txt;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0000E1EE File Offset: 0x0000C3EE
		internal SimpleLayout(LayoutRenderer[] renderers, string text, ConfigurationItemFactory configurationItemFactory)
		{
			this.configurationItemFactory = configurationItemFactory;
			this.SetRenderers(renderers, text);
		}

		/// <summary>
		/// Gets or sets the layout text.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x0000E205 File Offset: 0x0000C405
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x0000E210 File Offset: 0x0000C410
		public string Text
		{
			get
			{
				return this.layoutText;
			}
			set
			{
				string text;
				LayoutRenderer[] renderers = LayoutParser.CompileLayout(this.configurationItemFactory, new SimpleStringReader(value), false, out text);
				this.SetRenderers(renderers, text);
			}
		}

		/// <summary>
		/// Gets a collection of <see cref="T:NLog.LayoutRenderers.LayoutRenderer" /> objects that make up this layout.
		/// </summary>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0000E23A File Offset: 0x0000C43A
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0000E242 File Offset: 0x0000C442
		public ReadOnlyCollection<LayoutRenderer> Renderers { get; private set; }

		/// <summary>
		/// Converts a text to a simple layout.
		/// </summary>
		/// <param name="text">Text to be converted.</param>
		/// <returns>A <see cref="T:NLog.Layouts.SimpleLayout" /> object.</returns>
		// Token: 0x0600051A RID: 1306 RVA: 0x0000E24B File Offset: 0x0000C44B
		public new static implicit operator SimpleLayout(string text)
		{
			return new SimpleLayout(text);
		}

		/// <summary>
		/// Escapes the passed text so that it can
		/// be used literally in all places where
		/// layout is normally expected without being
		/// treated as layout.
		/// </summary>
		/// <param name="text">The text to be escaped.</param>
		/// <returns>The escaped text.</returns>
		/// <remarks>
		/// Escaping is done by replacing all occurences of
		/// '${' with '${literal:text=${}'
		/// </remarks>
		// Token: 0x0600051B RID: 1307 RVA: 0x0000E253 File Offset: 0x0000C453
		public static string Escape(string text)
		{
			return text.Replace("${", "${literal:text=${}");
		}

		/// <summary>
		/// Evaluates the specified text by expadinging all layout renderers.
		/// </summary>
		/// <param name="text">The text to be evaluated.</param>
		/// <param name="logEvent">Log event to be used for evaluation.</param>
		/// <returns>The input text with all occurences of ${} replaced with
		/// values provided by the appropriate layout renderers.</returns>
		// Token: 0x0600051C RID: 1308 RVA: 0x0000E268 File Offset: 0x0000C468
		public static string Evaluate(string text, LogEventInfo logEvent)
		{
			SimpleLayout simpleLayout = new SimpleLayout(text);
			return simpleLayout.Render(logEvent);
		}

		/// <summary>
		/// Evaluates the specified text by expadinging all layout renderers
		/// in new <see cref="T:NLog.LogEventInfo" /> context.
		/// </summary>
		/// <param name="text">The text to be evaluated.</param>
		/// <returns>The input text with all occurences of ${} replaced with
		/// values provided by the appropriate layout renderers.</returns>
		// Token: 0x0600051D RID: 1309 RVA: 0x0000E283 File Offset: 0x0000C483
		public static string Evaluate(string text)
		{
			return SimpleLayout.Evaluate(text, LogEventInfo.CreateNullEvent());
		}

		/// <summary>
		/// Returns a <see cref="T:System.String"></see> that represents the current object.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String"></see> that represents the current object.
		/// </returns>
		// Token: 0x0600051E RID: 1310 RVA: 0x0000E290 File Offset: 0x0000C490
		public override string ToString()
		{
			return "'" + this.Text + "'";
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0000E2A8 File Offset: 0x0000C4A8
		internal void SetRenderers(LayoutRenderer[] renderers, string text)
		{
			this.Renderers = new ReadOnlyCollection<LayoutRenderer>(renderers);
			if (this.Renderers.Count == 1 && this.Renderers[0] is LiteralLayoutRenderer)
			{
				this.fixedText = ((LiteralLayoutRenderer)this.Renderers[0]).Text;
			}
			else
			{
				this.fixedText = null;
			}
			this.layoutText = text;
		}

		/// <summary>
		/// Renders the layout for the specified logging event by invoking layout renderers
		/// that make up the event.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		/// <returns>The rendered layout.</returns>
		// Token: 0x06000520 RID: 1312 RVA: 0x0000E310 File Offset: 0x0000C510
		protected override string GetFormattedMessage(LogEventInfo logEvent)
		{
			if (this.fixedText != null)
			{
				return this.fixedText;
			}
			string result;
			if (logEvent.TryGetCachedLayoutValue(this, out result))
			{
				return result;
			}
			int num = this.maxRenderedLength;
			if (num > 16384)
			{
				num = 16384;
			}
			StringBuilder stringBuilder = new StringBuilder(num);
			foreach (LayoutRenderer layoutRenderer in this.Renderers)
			{
				try
				{
					layoutRenderer.Render(stringBuilder, logEvent);
				}
				catch (Exception ex)
				{
					if (ex.MustBeRethrown())
					{
						throw;
					}
					if (InternalLogger.IsWarnEnabled)
					{
						InternalLogger.Warn("Exception in {0}.Append(): {1}.", new object[]
						{
							layoutRenderer.GetType().FullName,
							ex
						});
					}
				}
			}
			if (stringBuilder.Length > this.maxRenderedLength)
			{
				this.maxRenderedLength = stringBuilder.Length;
			}
			string text = stringBuilder.ToString();
			logEvent.AddCachedLayoutValue(this, text);
			return text;
		}

		// Token: 0x040001CE RID: 462
		private const int MaxInitialRenderBufferLength = 16384;

		// Token: 0x040001CF RID: 463
		private int maxRenderedLength;

		// Token: 0x040001D0 RID: 464
		private string fixedText;

		// Token: 0x040001D1 RID: 465
		private string layoutText;

		// Token: 0x040001D2 RID: 466
		private ConfigurationItemFactory configurationItemFactory;
	}
}
