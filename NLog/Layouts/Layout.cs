using System;
using System.ComponentModel;
using NLog.Config;
using NLog.Internal;

namespace NLog.Layouts
{
	/// <summary>
	/// Abstract interface that layouts must implement.
	/// </summary>
	// Token: 0x020000D4 RID: 212
	[NLogConfigurationItem]
	public abstract class Layout : ISupportsInitialize, IRenderable
	{
		/// <summary>
		/// Gets a value indicating whether this layout is thread-agnostic (can be rendered on any thread).
		/// </summary>
		/// <remarks>
		/// Layout is thread-agnostic if it has been marked with [ThreadAgnostic] attribute and all its children are
		/// like that as well.
		/// Thread-agnostic layouts only use contents of <see cref="T:NLog.LogEventInfo" /> for its output.
		/// </remarks>
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0000D671 File Offset: 0x0000B871
		internal bool IsThreadAgnostic
		{
			get
			{
				return this.threadAgnostic;
			}
		}

		/// <summary>
		/// Gets the logging configuration this target is part of.
		/// </summary>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0000D679 File Offset: 0x0000B879
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x0000D681 File Offset: 0x0000B881
		private protected LoggingConfiguration LoggingConfiguration { protected get; private set; }

		/// <summary>
		/// Converts a given text to a <see cref="T:NLog.Layouts.Layout" />.
		/// </summary>
		/// <param name="text">Text to be converted.</param>
		/// <returns><see cref="T:NLog.Layouts.SimpleLayout" /> object represented by the text.</returns>
		// Token: 0x060004DC RID: 1244 RVA: 0x0000D68A File Offset: 0x0000B88A
		public static implicit operator Layout([Localizable(false)] string text)
		{
			return Layout.FromString(text);
		}

		/// <summary>
		/// Implicitly converts the specified string to a <see cref="T:NLog.Layouts.SimpleLayout" />.
		/// </summary>
		/// <param name="layoutText">The layout string.</param>
		/// <returns>Instance of <see cref="T:NLog.Layouts.SimpleLayout" />.</returns>
		// Token: 0x060004DD RID: 1245 RVA: 0x0000D692 File Offset: 0x0000B892
		public static Layout FromString(string layoutText)
		{
			return Layout.FromString(layoutText, ConfigurationItemFactory.Default);
		}

		/// <summary>
		/// Implicitly converts the specified string to a <see cref="T:NLog.Layouts.SimpleLayout" />.
		/// </summary>
		/// <param name="layoutText">The layout string.</param>
		/// <param name="configurationItemFactory">The NLog factories to use when resolving layout renderers.</param>
		/// <returns>Instance of <see cref="T:NLog.Layouts.SimpleLayout" />.</returns>
		// Token: 0x060004DE RID: 1246 RVA: 0x0000D69F File Offset: 0x0000B89F
		public static Layout FromString(string layoutText, ConfigurationItemFactory configurationItemFactory)
		{
			return new SimpleLayout(layoutText, configurationItemFactory);
		}

		/// <summary>
		/// Precalculates the layout for the specified log event and stores the result
		/// in per-log event cache.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <remarks>
		/// Calling this method enables you to store the log event in a buffer
		/// and/or potentially evaluate it in another thread even though the 
		/// layout may contain thread-dependent renderer.
		/// </remarks>
		// Token: 0x060004DF RID: 1247 RVA: 0x0000D6A8 File Offset: 0x0000B8A8
		public virtual void Precalculate(LogEventInfo logEvent)
		{
			if (!this.threadAgnostic)
			{
				this.Render(logEvent);
			}
		}

		/// <summary>
		/// Renders the event info in layout.
		/// </summary>
		/// <param name="logEvent">The event info.</param>
		/// <returns>String representing log event.</returns>
		// Token: 0x060004E0 RID: 1248 RVA: 0x0000D6BA File Offset: 0x0000B8BA
		public string Render(LogEventInfo logEvent)
		{
			if (!this.isInitialized)
			{
				this.isInitialized = true;
				this.InitializeLayout();
			}
			return this.GetFormattedMessage(logEvent);
		}

		/// <summary>
		/// Initializes this instance.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x060004E1 RID: 1249 RVA: 0x0000D6D8 File Offset: 0x0000B8D8
		void ISupportsInitialize.Initialize(LoggingConfiguration configuration)
		{
			this.Initialize(configuration);
		}

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x060004E2 RID: 1250 RVA: 0x0000D6E1 File Offset: 0x0000B8E1
		void ISupportsInitialize.Close()
		{
			this.Close();
		}

		/// <summary>
		/// Initializes this instance.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x060004E3 RID: 1251 RVA: 0x0000D6EC File Offset: 0x0000B8EC
		internal void Initialize(LoggingConfiguration configuration)
		{
			if (!this.isInitialized)
			{
				this.LoggingConfiguration = configuration;
				this.isInitialized = true;
				this.threadAgnostic = true;
				foreach (object obj in ObjectGraphScanner.FindReachableObjects<object>(new object[]
				{
					this
				}))
				{
					if (!obj.GetType().IsDefined(typeof(ThreadAgnosticAttribute), true))
					{
						this.threadAgnostic = false;
						break;
					}
				}
				this.InitializeLayout();
			}
		}

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x060004E4 RID: 1252 RVA: 0x0000D761 File Offset: 0x0000B961
		internal void Close()
		{
			if (this.isInitialized)
			{
				this.LoggingConfiguration = null;
				this.isInitialized = false;
				this.CloseLayout();
			}
		}

		/// <summary>
		/// Initializes the layout.
		/// </summary>
		// Token: 0x060004E5 RID: 1253 RVA: 0x0000D77F File Offset: 0x0000B97F
		protected virtual void InitializeLayout()
		{
		}

		/// <summary>
		/// Closes the layout.
		/// </summary>
		// Token: 0x060004E6 RID: 1254 RVA: 0x0000D781 File Offset: 0x0000B981
		protected virtual void CloseLayout()
		{
		}

		/// <summary>
		/// Renders the layout for the specified logging event by invoking layout renderers.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		/// <returns>The rendered layout.</returns>
		// Token: 0x060004E7 RID: 1255
		protected abstract string GetFormattedMessage(LogEventInfo logEvent);

		// Token: 0x040001B9 RID: 441
		private bool isInitialized;

		// Token: 0x040001BA RID: 442
		private bool threadAgnostic;
	}
}
