using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Net.Mail;
using System.Text;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Sends log messages by email using SMTP protocol.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/Mail_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Mail/Simple/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Mail/Simple/Example.cs" />
	/// <p>
	/// Mail target works best when used with BufferingWrapper target
	/// which lets you send multiple log messages in single mail
	/// </p>
	/// <p>
	/// To set up the buffered mail target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Mail/Buffered/NLog.config" />
	/// <p>
	/// To set up the buffered mail target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Mail/Buffered/Example.cs" />
	/// </example>
	// Token: 0x02000111 RID: 273
	[Target("Mail")]
	public class MailTarget : TargetWithLayoutHeaderAndFooter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MailTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x060008DC RID: 2268 RVA: 0x000187E4 File Offset: 0x000169E4
		public MailTarget()
		{
			this.Body = "${message}${newline}";
			this.Subject = "Message from NLog on ${machinename}";
			this.Encoding = Encoding.UTF8;
			this.SmtpPort = 25;
			this.SmtpAuthentication = SmtpAuthenticationMode.None;
		}

		/// <summary>
		/// Gets or sets sender's email address (e.g. joe@domain.com).
		/// </summary>
		/// <docgen category="Message Options" order="10" />
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00018831 File Offset: 0x00016A31
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x00018839 File Offset: 0x00016A39
		[RequiredParameter]
		public Layout From { get; set; }

		/// <summary>
		/// Gets or sets recipients' email addresses separated by semicolons (e.g. john@domain.com;jane@domain.com).
		/// </summary>
		/// <docgen category="Message Options" order="11" />
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00018842 File Offset: 0x00016A42
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x0001884A File Offset: 0x00016A4A
		[RequiredParameter]
		public Layout To { get; set; }

		/// <summary>
		/// Gets or sets CC email addresses separated by semicolons (e.g. john@domain.com;jane@domain.com).
		/// </summary>
		/// <docgen category="Message Options" order="12" />
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00018853 File Offset: 0x00016A53
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x0001885B File Offset: 0x00016A5B
		public Layout CC { get; set; }

		/// <summary>
		/// Gets or sets BCC email addresses separated by semicolons (e.g. john@domain.com;jane@domain.com).
		/// </summary>
		/// <docgen category="Message Options" order="13" />
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00018864 File Offset: 0x00016A64
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x0001886C File Offset: 0x00016A6C
		public Layout Bcc { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to add new lines between log entries.
		/// </summary>
		/// <value>A value of <c>true</c> if new lines should be added; otherwise, <c>false</c>.</value>
		/// <docgen category="Layout Options" order="99" />
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00018875 File Offset: 0x00016A75
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x0001887D File Offset: 0x00016A7D
		public bool AddNewLines { get; set; }

		/// <summary>
		/// Gets or sets the mail subject.
		/// </summary>
		/// <docgen category="Message Options" order="5" />
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00018886 File Offset: 0x00016A86
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x0001888E File Offset: 0x00016A8E
		[DefaultValue("Message from NLog on ${machinename}")]
		[RequiredParameter]
		public Layout Subject { get; set; }

		/// <summary>
		/// Gets or sets mail message body (repeated for each log message send in one mail).
		/// </summary>
		/// <remarks>Alias for the <c>Layout</c> property.</remarks>
		/// <docgen category="Message Options" order="6" />
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00018897 File Offset: 0x00016A97
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x0001889F File Offset: 0x00016A9F
		[DefaultValue("${message}")]
		public Layout Body
		{
			get
			{
				return this.Layout;
			}
			set
			{
				this.Layout = value;
			}
		}

		/// <summary>
		/// Gets or sets encoding to be used for sending e-mail.
		/// </summary>
		/// <docgen category="Layout Options" order="20" />
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x000188A8 File Offset: 0x00016AA8
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x000188B0 File Offset: 0x00016AB0
		[DefaultValue("UTF8")]
		public Encoding Encoding { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to send message as HTML instead of plain text.
		/// </summary>
		/// <docgen category="Layout Options" order="11" />
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x000188B9 File Offset: 0x00016AB9
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x000188C1 File Offset: 0x00016AC1
		[DefaultValue(false)]
		public bool Html { get; set; }

		/// <summary>
		/// Gets or sets SMTP Server to be used for sending.
		/// </summary>
		/// <docgen category="SMTP Options" order="10" />
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x000188CA File Offset: 0x00016ACA
		// (set) Token: 0x060008F0 RID: 2288 RVA: 0x000188D2 File Offset: 0x00016AD2
		[RequiredParameter]
		public Layout SmtpServer { get; set; }

		/// <summary>
		/// Gets or sets SMTP Authentication mode.
		/// </summary>
		/// <docgen category="SMTP Options" order="11" />
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x000188DB File Offset: 0x00016ADB
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x000188E3 File Offset: 0x00016AE3
		[DefaultValue("None")]
		public SmtpAuthenticationMode SmtpAuthentication { get; set; }

		/// <summary>
		/// Gets or sets the username used to connect to SMTP server (used when SmtpAuthentication is set to "basic").
		/// </summary>
		/// <docgen category="SMTP Options" order="12" />
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x000188EC File Offset: 0x00016AEC
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x000188F4 File Offset: 0x00016AF4
		public Layout SmtpUserName { get; set; }

		/// <summary>
		/// Gets or sets the password used to authenticate against SMTP server (used when SmtpAuthentication is set to "basic").
		/// </summary>
		/// <docgen category="SMTP Options" order="13" />
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x000188FD File Offset: 0x00016AFD
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x00018905 File Offset: 0x00016B05
		public Layout SmtpPassword { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether SSL (secure sockets layer) should be used when communicating with SMTP server.
		/// </summary>
		/// <docgen category="SMTP Options" order="14" />
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x0001890E File Offset: 0x00016B0E
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x00018916 File Offset: 0x00016B16
		[DefaultValue(false)]
		public bool EnableSsl { get; set; }

		/// <summary>
		/// Gets or sets the port number that SMTP Server is listening on.
		/// </summary>
		/// <docgen category="SMTP Options" order="15" />
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x0001891F File Offset: 0x00016B1F
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x00018927 File Offset: 0x00016B27
		[DefaultValue(25)]
		public int SmtpPort { get; set; }

		// Token: 0x060008FB RID: 2299 RVA: 0x00018930 File Offset: 0x00016B30
		internal virtual ISmtpClient CreateSmtpClient()
		{
			return new MySmtpClient();
		}

		/// <summary>
		/// Renders the logging event message and adds it to the internal ArrayList of log messages.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x060008FC RID: 2300 RVA: 0x00018938 File Offset: 0x00016B38
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			this.Write(new AsyncLogEventInfo[]
			{
				logEvent
			});
		}

		/// <summary>
		/// Renders an array logging events.
		/// </summary>
		/// <param name="logEvents">Array of logging events.</param>
		// Token: 0x060008FD RID: 2301 RVA: 0x00018970 File Offset: 0x00016B70
		protected override void Write(AsyncLogEventInfo[] logEvents)
		{
			foreach (KeyValuePair<string, List<AsyncLogEventInfo>> keyValuePair in logEvents.BucketSort((AsyncLogEventInfo c) => this.GetSmtpSettingsKey(c.LogEvent)))
			{
				List<AsyncLogEventInfo> value = keyValuePair.Value;
				this.ProcessSingleMailMessage(value);
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x000189D8 File Offset: 0x00016BD8
		private void ProcessSingleMailMessage(List<AsyncLogEventInfo> events)
		{
			try
			{
				LogEventInfo logEvent = events[0].LogEvent;
				LogEventInfo logEvent2 = events[events.Count - 1].LogEvent;
				StringBuilder stringBuilder = new StringBuilder();
				if (base.Header != null)
				{
					stringBuilder.Append(base.Header.Render(logEvent));
					if (this.AddNewLines)
					{
						stringBuilder.Append("\n");
					}
				}
				foreach (AsyncLogEventInfo asyncLogEventInfo in events)
				{
					stringBuilder.Append(this.Layout.Render(asyncLogEventInfo.LogEvent));
					if (this.AddNewLines)
					{
						stringBuilder.Append("\n");
					}
				}
				if (base.Footer != null)
				{
					stringBuilder.Append(base.Footer.Render(logEvent2));
					if (this.AddNewLines)
					{
						stringBuilder.Append("\n");
					}
				}
				using (MailMessage mailMessage = new MailMessage())
				{
					this.SetupMailMessage(mailMessage, logEvent2);
					mailMessage.Body = stringBuilder.ToString();
					using (ISmtpClient smtpClient = this.CreateSmtpClient())
					{
						smtpClient.Host = this.SmtpServer.Render(logEvent2);
						smtpClient.Port = this.SmtpPort;
						smtpClient.EnableSsl = this.EnableSsl;
						InternalLogger.Debug("Sending mail to {0} using {1}:{2} (ssl={3})", new object[]
						{
							mailMessage.To,
							smtpClient.Host,
							smtpClient.Port,
							smtpClient.EnableSsl
						});
						InternalLogger.Trace("  Subject: '{0}'", new object[]
						{
							mailMessage.Subject
						});
						InternalLogger.Trace("  From: '{0}'", new object[]
						{
							mailMessage.From.ToString()
						});
						if (this.SmtpAuthentication == SmtpAuthenticationMode.Ntlm)
						{
							InternalLogger.Trace("  Using NTLM authentication.");
							smtpClient.Credentials = CredentialCache.DefaultNetworkCredentials;
						}
						else if (this.SmtpAuthentication == SmtpAuthenticationMode.Basic)
						{
							string text = this.SmtpUserName.Render(logEvent2);
							string text2 = this.SmtpPassword.Render(logEvent2);
							InternalLogger.Trace("  Using basic authentication: Username='{0}' Password='{1}'", new object[]
							{
								text,
								new string('*', text2.Length)
							});
							smtpClient.Credentials = new NetworkCredential(text, text2);
						}
						smtpClient.Send(mailMessage);
						foreach (AsyncLogEventInfo asyncLogEventInfo2 in events)
						{
							asyncLogEventInfo2.Continuation(null);
						}
					}
				}
			}
			catch (Exception exception)
			{
				if (exception.MustBeRethrown())
				{
					throw;
				}
				foreach (AsyncLogEventInfo asyncLogEventInfo3 in events)
				{
					asyncLogEventInfo3.Continuation(exception);
				}
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00018D68 File Offset: 0x00016F68
		private string GetSmtpSettingsKey(LogEventInfo logEvent)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.From.Render(logEvent));
			stringBuilder.Append("|");
			stringBuilder.Append(this.To.Render(logEvent));
			stringBuilder.Append("|");
			if (this.CC != null)
			{
				stringBuilder.Append(this.CC.Render(logEvent));
			}
			stringBuilder.Append("|");
			if (this.Bcc != null)
			{
				stringBuilder.Append(this.Bcc.Render(logEvent));
			}
			stringBuilder.Append("|");
			stringBuilder.Append(this.SmtpServer.Render(logEvent));
			if (this.SmtpPassword != null)
			{
				stringBuilder.Append(this.SmtpPassword.Render(logEvent));
			}
			stringBuilder.Append("|");
			if (this.SmtpUserName != null)
			{
				stringBuilder.Append(this.SmtpUserName.Render(logEvent));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00018E64 File Offset: 0x00017064
		private void SetupMailMessage(MailMessage msg, LogEventInfo logEvent)
		{
			msg.From = new MailAddress(this.From.Render(logEvent));
			foreach (string addresses in this.To.Render(logEvent).Split(new char[]
			{
				';'
			}))
			{
				msg.To.Add(addresses);
			}
			if (this.Bcc != null)
			{
				foreach (string addresses2 in this.Bcc.Render(logEvent).Split(new char[]
				{
					';'
				}))
				{
					msg.Bcc.Add(addresses2);
				}
			}
			if (this.CC != null)
			{
				foreach (string addresses3 in this.CC.Render(logEvent).Split(new char[]
				{
					';'
				}))
				{
					msg.CC.Add(addresses3);
				}
			}
			msg.Subject = this.Subject.Render(logEvent);
			msg.BodyEncoding = this.Encoding;
			msg.IsBodyHtml = this.Html;
			msg.Priority = MailPriority.Normal;
		}
	}
}
