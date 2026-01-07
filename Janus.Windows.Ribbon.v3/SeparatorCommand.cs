using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000011 RID: 17
	public class SeparatorCommand : CommandBase, JNSA, JNSB
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x00011398 File Offset: 0x0000F598
		public SeparatorCommand()
		{
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x000113A0 File Offset: 0x0000F5A0
		public SeparatorCommand(string key) : base(key)
		{
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000113A9 File Offset: 0x0000F5A9
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = global::a.a("");
			this.a = new RibbonForegroundStyle(this);
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x000113CD File Offset: 0x0000F5CD
		// (set) Token: 0x060003AA RID: 938 RVA: 0x000113D5 File Offset: 0x0000F5D5
		[Description("The text to be displayed (rather than a horizontal line).")]
		[DefaultValue("")]
		[Localizable(true)]
		public string Title
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒽᓒᓝᓕᓎ"));
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0001140F File Offset: 0x0000F60F
		[Description("Represents the object that holds the the color and FontStyle used to draw the command´s text.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonForegroundStyle ForegroundStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00011417 File Offset: 0x0000F617
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.Separator;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0001141B File Offset: 0x0000F61B
		bool JNSA.HasKeyTip
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0001141E File Offset: 0x0000F61E
		string JNSA.KeyTip
		{
			get
			{
				return global::a.a("");
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001142A File Offset: 0x0000F62A
		void JNSB.Invalidate()
		{
			base.l();
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00011434 File Offset: 0x0000F634
		public override object Clone()
		{
			SeparatorCommand separatorCommand = new SeparatorCommand();
			separatorCommand.Enabled = this.Enabled;
			separatorCommand.Key = base.Key;
			separatorCommand.Tag = base.Tag;
			separatorCommand.a = this.a;
			separatorCommand.Visible = base.Visible;
			separatorCommand.a = this.a.a(separatorCommand);
			separatorCommand.AllowAddToQuickAccessBar = base.AllowAddToQuickAccessBar;
			return separatorCommand;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x000114A4 File Offset: 0x0000F6A4
		internal override void Serialize(JanusLayoutWriter writer)
		{
			base.Serialize(writer);
			if (this.a.a())
			{
				writer.AddValue(global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a.Length > 0)
			{
				writer.AddValue(global::a.a("ᒽᓒᓝᓕᓎ"), this.a);
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00011500 File Offset: 0x0000F700
		internal override void Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			PropertyValue propertyValue = reader[global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.c();
			}
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓒᓝᓕᓎ"), typeof(string), global::a.a(""));
		}

		// Token: 0x04000123 RID: 291
		private new string a;

		// Token: 0x04000124 RID: 292
		private new RibbonForegroundStyle a;
	}
}
