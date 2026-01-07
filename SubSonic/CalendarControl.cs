using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SubSonic
{
	/// <summary>
	/// Summary description for CalendarControl.
	/// </summary>
	// Token: 0x02000044 RID: 68
	public class CalendarControl : TextBox
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.CalendarControl" /> class.
		/// </summary>
		// Token: 0x06000347 RID: 839 RVA: 0x0000DFB8 File Offset: 0x0000C1B8
		public CalendarControl()
		{
			this.DisplayFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
			if (!string.IsNullOrEmpty(this.DisplayFormat))
			{
				char c = CultureInfo.CurrentCulture.DateTimeFormat.DateSeparator[0];
				string[] array = this.DisplayFormat.Split(new char[]
				{
					c
				});
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < array.Length; i++)
				{
					stringBuilder.Append("%");
					stringBuilder.Append(array[i][0]);
					if (i + 1 != array.Length)
					{
						stringBuilder.Append(c);
					}
				}
				this.JavaScriptFormat = stringBuilder.ToString().ToLower() + " %I:%M %p";
			}
			else
			{
				this.DisplayFormat = "MM/dd/yyyy";
				this.JavaScriptFormat = "%m/%d/%Y %I:%M %p";
			}
			this.Language = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
		}

		/// <summary>
		/// Gets the calendar image.
		/// </summary>
		/// <value>The calendar image.</value>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000E0AC File Offset: 0x0000C2AC
		private Image CalendarImage
		{
			get
			{
				if (this.imgCalendar == null)
				{
					this.imgCalendar = new Image();
					this.imgCalendar.ID = "imgCalendar" + this.ClientID;
					this.imgCalendar.ImageAlign = ImageAlign.AbsMiddle;
					this.imgCalendar.ImageUrl = this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "SubSonic.Controls.Calendar.skin.calendar.gif");
					this.imgCalendar.Style.Add("margin-left", "5px");
				}
				return this.imgCalendar;
			}
		}

		/// <summary>
		/// Gets or sets the display format.
		/// </summary>
		/// <value>The display format.</value>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000E139 File Offset: 0x0000C339
		// (set) Token: 0x0600034A RID: 842 RVA: 0x0000E141 File Offset: 0x0000C341
		[DefaultValue("MM/dd/yyyy")]
		public string DisplayFormat
		{
			get
			{
				return this.displayFormat;
			}
			set
			{
				this.displayFormat = value;
			}
		}

		/// <summary>
		/// Gets or sets the java script format.
		/// </summary>
		/// <value>The java script format.</value>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000E14A File Offset: 0x0000C34A
		// (set) Token: 0x0600034C RID: 844 RVA: 0x0000E152 File Offset: 0x0000C352
		[DefaultValue("%m/%d/%Y %I:%M %p")]
		public string JavaScriptFormat
		{
			get
			{
				return this.javaScriptFormat;
			}
			set
			{
				this.javaScriptFormat = value;
			}
		}

		/// <summary>
		/// Gets or sets the language.
		/// </summary>
		/// <value>The language.</value>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000E15B File Offset: 0x0000C35B
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0000E163 File Offset: 0x0000C363
		[DefaultValue("en")]
		public string Language
		{
			get
			{
				return this.language;
			}
			set
			{
				this.language = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [show time].
		/// </summary>
		/// <value><c>true</c> if [show time]; otherwise, <c>false</c>.</value>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000E16C File Offset: 0x0000C36C
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0000E174 File Offset: 0x0000C374
		public bool ShowTime
		{
			get
			{
				return this.showTime;
			}
			set
			{
				this.showTime = value;
			}
		}

		/// <summary>
		/// Gets or sets the selected date.
		/// </summary>
		/// <value>The selected date.</value>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000E180 File Offset: 0x0000C380
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0000E1CC File Offset: 0x0000C3CC
		public DateTime? SelectedDate
		{
			get
			{
				string text = this.Text.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					DateTime value;
					if (DateTime.TryParse(text, out value))
					{
						this.selectedDate = new DateTime?(value);
					}
				}
				else
				{
					this.selectedDate = null;
				}
				return this.selectedDate;
			}
			set
			{
				this.selectedDate = value;
				if (this.selectedDate != null)
				{
					this.Text = this.selectedDate.Value.ToString(this.DisplayFormat);
					return;
				}
				this.Text = string.Empty;
			}
		}

		/// <summary>
		/// Registers client script for generating postback events prior to rendering on the client, if <see cref="P:System.Web.UI.WebControls.TextBox.AutoPostBack" /> is true.
		/// </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06000353 RID: 851 RVA: 0x0000E218 File Offset: 0x0000C418
		protected override void OnPreRender(EventArgs e)
		{
			string text = "<link href='" + this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "SubSonic.Controls.Calendar.skin.theme.css") + "' rel='stylesheet' type='text/css' />";
			this.Page.Header.Controls.Add(new LiteralControl(text));
			this.Page.ClientScript.RegisterClientScriptInclude("CalendarMain", this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "SubSonic.Controls.Calendar.calendar.js"));
			this.Page.ClientScript.RegisterClientScriptInclude("CalendarSetup", this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "SubSonic.Controls.Calendar.calendar-setup.js"));
			if (string.IsNullOrEmpty(this.Language))
			{
				this.Language = "en";
			}
			if (Assembly.GetExecutingAssembly().GetManifestResourceStream("SubSonic.Controls.Calendar.lang.calendar-" + this.Language + ".js") == null)
			{
				this.Page.ClientScript.RegisterClientScriptInclude("CalendarLanguage", this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "SubSonic.Controls.Calendar.lang.calendar-en.js"));
			}
			else
			{
				this.Page.ClientScript.RegisterClientScriptInclude("CalendarLanguage", this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "SubSonic.Controls.Calendar.lang.calendar-" + this.Language + ".js"));
			}
			base.OnPreRender(e);
		}

		/// <summary>
		/// Renders the <see cref="T:System.Web.UI.WebControls.TextBox" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.
		/// </summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered output.</param>
		// Token: 0x06000354 RID: 852 RVA: 0x0000E380 File Offset: 0x0000C580
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.SelectedDate == DateTime.MinValue)
			{
				this.SelectedDate = new DateTime?(DateTime.Now);
			}
			writer.WriteLine("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\">");
			writer.WriteLine("<tr>");
			writer.WriteLine("<td>");
			base.Render(writer);
			writer.WriteLine("</td><td>");
			if (this.Enabled)
			{
				this.CalendarImage.RenderControl(writer);
			}
			writer.WriteLine("</td>");
			writer.WriteLine("</tr>");
			writer.WriteLine("</table>");
			if (this.Enabled)
			{
				this.Page.ClientScript.RegisterStartupScript(typeof(Page), "Calendar" + this.ClientID, string.Concat(new object[]
				{
					"<script type=\"text/javascript\">Calendar.setup( { inputField: \"",
					this.ClientID,
					"\", ifFormat: \"",
					this.JavaScriptFormat,
					"\", button: \"",
					this.CalendarImage.ClientID,
					"\", date: \"",
					this.SelectedDate,
					"\", showsTime: ",
					this.ShowTime ? "true" : "false",
					" } );</script>"
				}));
			}
		}

		// Token: 0x040001F2 RID: 498
		private const string DEFAULT_FORMAT = "MM/dd/yyyy";

		// Token: 0x040001F3 RID: 499
		private const string DEFAULT_INVALID_DATE = "Please enter a valid date.";

		// Token: 0x040001F4 RID: 500
		private const string DEFAULT_JAVASCRIPT_FORMAT = "%m/%d/%Y %I:%M %p";

		// Token: 0x040001F5 RID: 501
		private const string DEFAULT_LANGUAGE = "en";

		// Token: 0x040001F6 RID: 502
		private string displayFormat;

		// Token: 0x040001F7 RID: 503
		private Image imgCalendar;

		// Token: 0x040001F8 RID: 504
		private string javaScriptFormat;

		// Token: 0x040001F9 RID: 505
		private string language;

		// Token: 0x040001FA RID: 506
		private DateTime? selectedDate;

		// Token: 0x040001FB RID: 507
		private bool showTime = true;
	}
}
