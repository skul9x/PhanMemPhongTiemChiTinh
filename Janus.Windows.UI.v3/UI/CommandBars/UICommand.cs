using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Drawing.Design;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.EditControls;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000012 RID: 18
	[DefaultEvent("Click")]
	[DesignerSerializer(typeof(UICommandSerializer), typeof(CodeDomSerializer))]
	[ToolboxItem(false)]
	[TypeConverter(typeof(UICommandConverter))]
	[DefaultProperty("CommandType")]
	[DesignTimeVisible(false)]
	public class UICommand : Component, IDisposable, JNSA, IFormatStyleOwner, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0001BF27 File Offset: 0x0001A127
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.Key;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001BF2F File Offset: 0x0001A12F
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0001BF32 File Offset: 0x0001A132
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0001BF38 File Offset: 0x0001A138
		private void a(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ")];
			if (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				if (layoutReader != null)
				{
					int num = 0;
					UICommandCollection uicommandCollection = new UICommandCollection(this);
					PropertyValue propertyValue2 = layoutReader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num];
					while (propertyValue2 != null)
					{
						PropertyValue propertyValue3 = layoutReader[num];
						JanusLayoutReader layoutReader2 = propertyValue3.GetLayoutReader();
						string a_ = (string)JanusLayoutReader.GetPropertyValue(layoutReader2, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
						UICommand uicommand = this.Commands.a(a_);
						if (uicommand == null)
						{
							uicommand = new UICommand(propertyValue3.Name);
						}
						propertyValue3.DeserializeObject(uicommand);
						num++;
						propertyValue2 = layoutReader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍ") + num];
						uicommandCollection.c(uicommand);
					}
					this.Commands.g();
					this.a = uicommandCollection;
					return;
				}
			}
			else if (this.a != null)
			{
				this.a.g();
				this.a.a = this;
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0001C060 File Offset: 0x0001A260
		internal void a(PropertyValue A_1, UICommandManager A_2)
		{
			JanusLayoutReader layoutReader = A_1.GetLayoutReader();
			string text = (string)JanusLayoutReader.GetPropertyValue(layoutReader, global::a.a("ᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍ"), typeof(string), global::a.a(""));
			if (text.Length > 0)
			{
				if (A_2 != null)
				{
					UICommand uicommand = A_2.Commands.b(text);
					if (uicommand != null)
					{
						this.a(uicommand);
					}
					else if (this.CommandType == CommandType.Separator || text == global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"))
					{
						this.a(A_2.w());
					}
					else
					{
						this.m = text;
					}
				}
				else
				{
					this.m = text;
				}
			}
			PropertyValue propertyValue = layoutReader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ")];
			if (propertyValue != null)
			{
				JanusLayoutReader layoutReader2 = propertyValue.GetLayoutReader();
				if (layoutReader2 != null)
				{
					int num = layoutReader2.Count;
					if (layoutReader2[global::a.a("ᒶᓎᓛᓐᓎᓍᒬᓘᓖᓖᓊᓗᓍᓜ")] != null)
					{
						num--;
					}
					if (layoutReader2[global::a.a("ᒸᓛᓒᓐᓒᓗᓊᓕᒬᓘᓖᓖᓊᓗᓍᓜ")] != null)
					{
						num--;
					}
					DateTime dateTime = DateTime.MinValue;
					for (int i = 0; i < num; i++)
					{
						PropertyValue a_ = layoutReader2[i];
						UICommand uicommand2 = this.Commands[i];
						uicommand2.a(a_, A_2);
						if (uicommand2.aq() > dateTime)
						{
							dateTime = uicommand2.aq();
						}
					}
					foreach (object obj in this.Commands)
					{
						UICommand uicommand3 = (UICommand)obj;
						uicommand3.a(dateTime);
						if (uicommand3.aq() == DateTime.MinValue && uicommand3.FrequencyMode == FrequencyMode.Frequent)
						{
							uicommand3.b(dateTime);
						}
					}
				}
				this.Commands.b(propertyValue);
				this.Commands.a(propertyValue);
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0001C248 File Offset: 0x0001A448
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			this.a(reader);
			this.a = (CommandAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(CommandAlignment), CommandAlignment.Default);
			this.a = (ContentAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(ContentAlignment), ContentAlignment.Default);
			this.b = (ContentAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(ContentAlignment), ContentAlignment.Default);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.a = (TextImageRelation)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝᒲᓖᓊᓐᓎᒻᓎᓕᓊᓝᓒᓘᓗ"), typeof(TextImageRelation), TextImageRelation.Default);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒻᓎᓙᓕᓊᓌᓎᓊᓋᓕᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒯᓕᓘᓊᓝᓒᓗᓐᒬᓑᓒᓕᓍᓛᓎᓗ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.b = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓑᓎᓌᓔᓎᓍ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.b = (DateTime)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓜᓝᒬᓕᓒᓌᓔᓎᓍᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MinValue);
			this.a = (UICommandCategory)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢ"), typeof(UICommandCategory), null);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			this.a = (CommandStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒼᓝᓢᓕᓎ"), typeof(CommandStyle), CommandStyle.Default);
			this.a = (CommandType)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒽᓢᓙᓎ"), typeof(CommandType), CommandType.Command);
			this.n = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓀᓒᓍᓝᓑ"), typeof(int), -1);
			this.f = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			PropertyValue propertyValue = reader[global::a.a("ᒸᓛᓒᓐᓒᓗᓊᓕᒼᓑᓘᓛᓝᓌᓞᓝ")];
			if (propertyValue != null)
			{
				this.a = (Shortcut)propertyValue.GetValue(typeof(Shortcut));
			}
			else
			{
				this.a = null;
			}
			this.a = (FrequencyMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒯᓛᓎᓚᓞᓎᓗᓌᓢᒶᓘᓍᓎ"), typeof(FrequencyMode), FrequencyMode.Frequent);
			this.m = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓊᓢᓜᒯᓘᓛᒲᓗᓏᓛᓎᓚᓞᓎᓗᓌᓢ"), typeof(int), -1);
			this.a = (Cursor)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓞᓛᓜᓘᓛ"), typeof(Cursor), null);
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			this.i = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.i = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.j = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.j = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.g = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒱᓘᓝᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.g = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒱᓘᓝᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.h = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒱᓘᓝᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.h = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒱᓘᓝᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.e = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.e = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.f = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.f = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.c = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒮᓍᓒᓝᓊᓋᓕᓎᒬᓘᓗᓝᓛᓘᓕ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.m = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.h = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓠᒲᓗᒬᓞᓜᓝᓘᓖᓒᓣᓎᒭᓒᓊᓕᓘᓐ"), typeof(bool), true);
			this.c = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᒸᓛᓍᓎᓛ"), typeof(int), -1);
			this.a = (CommandMergeType)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᒽᓢᓙᓎ"), typeof(CommandMergeType), CommandMergeType.Default);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓘᓜᓒᓝᓒᓘᓗ"), typeof(int), -1);
			this.a = (UIPopupSettings)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓘᓙᓞᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), typeof(UIPopupSettings), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.k = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.k = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.l = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒼᓎᓕᓎᓌᓝᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.l = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒼᓎᓕᓎᓌᓝᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.Shortcut = (Shortcut)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓛᓝᓌᓞᓝ"), typeof(Shortcut), Shortcut.None);
			this.a = null;
			PropertyValue propertyValue2 = reader[global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.StateStyles);
			}
			string text = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						if (type != null)
						{
							this.b = PropertyValue.ConvertValue(text, type);
						}
						else
						{
							this.b = text;
						}
						goto IL_90E;
					}
					catch
					{
						this.b = text;
						goto IL_90E;
					}
				}
				this.b = text;
			}
			else
			{
				this.b = null;
			}
			IL_90E:
			this.o = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐᒼᓝᓛᓒᓗᓐ"), typeof(string), null);
			this.Text = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.p = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.d = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.e = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓍᓒᒵᓒᓜᓝ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			this.g = (InheritableBoolean)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓠᒽᓎᓡᓝᒲᓗᒬᓘᓗᓝᓊᓒᓗᓎᓛᓜ"), typeof(InheritableBoolean), InheritableBoolean.Default);
			object propertyValue3 = JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒬᓘᓕᓘᓛ"), typeof(Color), null);
			if (propertyValue3 != null)
			{
				this.ControlValue = (Color)propertyValue3;
				return;
			}
			string text3 = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓊᓖᓒᓕᓢ"), typeof(string), null);
			if (text3 != null)
			{
				this.ControlValue = new FontFamily(text3);
				return;
			}
			string text4 = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒿᓊᓕᓞᓎ"), typeof(string), null);
			if (text4 != null)
			{
				string text5 = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒿᓊᓕᓞᓎᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text5 != null)
				{
					try
					{
						Type type2 = Type.GetType(text5);
						this.ControlValue = PropertyValue.ConvertValue(text4, type2);
						return;
					}
					catch
					{
						this.ControlValue = text4;
						return;
					}
				}
				this.ControlValue = text4;
				return;
			}
			this.ControlValue = null;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001CD70 File Offset: 0x0001AF70
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != CommandAlignment.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒯᓕᓘᓊᓝᓒᓗᓐᒬᓑᓒᓕᓍᓛᓎᓗ"), this.a);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍ"), this.BaseCommand.Key);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢ"), this.a);
			}
			if (this.c.Length > 0)
			{
				info.AddValue(global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"), this.c);
			}
			if (this.b != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒬᓑᓎᓌᓔᓎᓍ"), this.b);
			}
			if (this.a != null && this.a.Count > 0 && this.b == null)
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
			if (this.a != CommandStyle.Default)
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != CommandType.Command)
			{
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒽᓢᓙᓎ"), this.a);
			}
			if (this.n != -1)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓀᓒᓍᓝᓑ"), this.n);
			}
			if (this.ControlValue != null)
			{
				if (this.ControlValue is Color)
				{
					Color color = (Color)this.ControlValue;
					info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒬᓘᓕᓘᓛ"), color);
				}
				else if (this.ControlValue is FontFamily)
				{
					FontFamily fontFamily = (FontFamily)this.ControlValue;
					info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓊᓖᓒᓕᓢ"), fontFamily.Name);
				}
				else
				{
					if (this.ControlValue.GetType() != typeof(string))
					{
						info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒿᓊᓕᓞᓎᒽᓢᓙᓎᒷᓊᓖᓎ"), this.ControlValue.GetType().FullName);
					}
					info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒿᓊᓕᓞᓎ"), this.ControlValue);
				}
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒬᓞᓛᓜᓘᓛ"), this.a);
			}
			if (this.b == null && this.m != -1)
			{
				info.AddValue(global::a.a("ᒭᓊᓢᓜᒯᓘᓛᒲᓗᓏᓛᓎᓚᓞᓎᓗᓌᓢ"), this.m);
			}
			if (this.b.Length > 0)
			{
				info.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), this.b);
			}
			if (this.f != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖ"), this.f);
			}
			if (this.h != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.h);
			}
			if (this.b == null && this.a != FrequencyMode.Frequent)
			{
				info.AddValue(global::a.a("ᒯᓛᓎᓚᓞᓎᓗᓌᓢᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.b != ContentAlignment.Default)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒻᓎᓙᓕᓊᓌᓎᓊᓋᓕᓎᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.c != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒲᓜᒮᓍᓒᓝᓊᓋᓕᓎᒬᓘᓗᓝᓛᓘᓕ"), this.c);
			}
			if (this.l())
			{
				if (this.Key.Length > 0)
				{
					info.AddValue(global::a.a("ᒴᓎᓢ"), this.Key);
				}
			}
			else if (this.m.Length > 0)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.m);
			}
			if (this.j != -1)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.j);
			}
			if (this.j.Length > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), this.j);
			}
			if (this.h != -1)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒱᓘᓝᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.h);
			}
			if (this.h.Length > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒱᓘᓝᒲᓖᓊᓐᓎᒴᓎᓢ"), this.h);
			}
			if (this.f != -1)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.f);
			}
			if (this.f.Length > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), this.f);
			}
			if (this.l != -1)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒼᓎᓕᓎᓌᓝᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.l);
			}
			if (this.l.Length > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒼᓎᓕᓎᓌᓝᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), this.l);
			}
			if (this.b == null && this.b != DateTime.MinValue)
			{
				info.AddValue(global::a.a("ᒵᓊᓜᓝᒬᓕᓒᓌᓔᓎᓍᒭᓊᓝᓎ"), this.b);
			}
			if (this.e != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒶᓍᓒᒵᓒᓜᓝ"), this.e);
			}
			if (this.c != -1)
			{
				info.AddValue(global::a.a("ᒶᓎᓛᓐᓎᒸᓛᓍᓎᓛ"), this.c);
			}
			if (this.a != CommandMergeType.Default)
			{
				info.AddValue(global::a.a("ᒶᓎᓛᓐᓎᒽᓢᓙᓎ"), this.a);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒷᓊᓖᓎ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒸᓛᓒᓐᓒᓗᓊᓕᒼᓑᓘᓛᓝᓌᓞᓝ"), this.a);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒹᓘᓙᓞᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.a >= 0)
			{
				info.AddValue(global::a.a("ᒹᓘᓜᓒᓝᓒᓘᓗ"), this.h());
			}
			if (this.a != Shortcut.None)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓛᓝᓌᓞᓝ"), this.a);
			}
			if (!this.a.IsEmpty)
			{
				info.AddValue(global::a.a("ᒼᓒᓣᓎ"), this.a);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒲᓗᒬᓞᓜᓝᓘᓖᓒᓣᓎᒭᓒᓊᓕᓘᓐ"), this.a);
			}
			if (this.g != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓎᓡᓝᒲᓗᒬᓘᓗᓝᓊᓒᓗᓎᓛᓜ"), this.g);
			}
			if (this.i != -1)
			{
				info.AddValue(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.i);
			}
			if (this.i.Length > 0)
			{
				info.AddValue(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), this.i);
			}
			if (this.g != -1)
			{
				info.AddValue(global::a.a("ᒱᓘᓝᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.g);
			}
			if (this.g.Length > 0)
			{
				info.AddValue(global::a.a("ᒱᓘᓝᒲᓖᓊᓐᓎᒴᓎᓢ"), this.g);
			}
			if (this.e != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.e);
			}
			if (this.e.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.e);
			}
			if (this.k != -1)
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.k);
			}
			if (this.k.Length > 0)
			{
				info.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), this.k);
			}
			if (this.a != null && this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.b != null)
			{
				if (this.b.GetType() != typeof(string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.b.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒽᓊᓐ"), this.b);
			}
			if (this.o != null)
			{
				info.AddValue(global::a.a("ᒽᓊᓐᒼᓝᓛᓒᓗᓐ"), this.o);
			}
			if (this.d.Length > 0)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.d);
			}
			if (this.a != ContentAlignment.Default)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != TextImageRelation.Default)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒲᓖᓊᓐᓎᒻᓎᓕᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.p != null && this.p.Length > 0)
			{
				info.AddValue(global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.p);
			}
			if (this.d != InheritableBoolean.Default)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.d);
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001D6E4 File Offset: 0x0001B8E4
		public UICommand(string key)
		{
			this.Key = key;
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001D88E File Offset: 0x0001BA8E
		public UICommand(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001D89C File Offset: 0x0001BA9C
		public UICommand(string key, string text, int imageIndex)
		{
			this.Key = key;
			this.Text = text;
			this.e = imageIndex;
			this.f = imageIndex;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001DA5C File Offset: 0x0001BC5C
		public UICommand(string key, string text, CommandType commandType)
		{
			this.Key = key;
			this.d = text;
			this.CommandType = commandType;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001DC14 File Offset: 0x0001BE14
		public UICommand()
		{
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001DDB8 File Offset: 0x0001BFB8
		public UICommand(string key, string text, int imageIndex, Shortcut shortcut)
		{
			this.Key = key;
			this.Text = text;
			this.e = imageIndex;
			this.f = imageIndex;
			this.a = shortcut;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001DF80 File Offset: 0x0001C180
		public UICommand(UICommand baseCommand)
		{
			while (baseCommand.BaseCommand != null)
			{
				baseCommand = baseCommand.BaseCommand;
			}
			this.a(baseCommand);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0001E13C File Offset: 0x0001C33C
		internal void a(UICommand A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.b(new EventHandler(this.e));
					this.b.ControlValueChanged -= this.d;
					this.b.h(new CommandEventHandler(this.c));
					this.b.b(new CommandEventHandler(this.f));
					this.b.d(new CommandEventHandler(this.g));
					this.b.p(new CommandEventHandler(this.h));
					this.b.n(new CommandEventHandler(this.i));
					this.b.b(new CommandClosingEventHandler(this.a));
					this.b.d(new JNSCJ(this.b));
					this.b.b(new JNSCJ(this.a));
					this.b.r(new CommandEventHandler(this.j));
					this.b.f(new CommandEventHandler(this.e));
					this.b.j(new CommandEventHandler(this.b));
					this.b.l(new CommandEventHandler(this.a));
				}
				if (A_1 == null)
				{
					this.m = this.b.Key;
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.a(new EventHandler(this.e));
					this.b.g(new CommandEventHandler(this.c));
					this.b.a(new CommandEventHandler(this.f));
					this.b.c(new CommandEventHandler(this.g));
					this.b.o(new CommandEventHandler(this.h));
					this.b.m(new CommandEventHandler(this.i));
					this.b.a(new CommandClosingEventHandler(this.a));
					this.b.c(new JNSCJ(this.b));
					this.b.a(new JNSCJ(this.a));
					if (!this.b.l())
					{
						this.b.q(new CommandEventHandler(this.j));
					}
					this.b.e(new CommandEventHandler(this.e));
					this.b.ControlValueChanged += this.d;
					this.b.i(new CommandEventHandler(this.b));
					this.b.k(new CommandEventHandler(this.a));
					if (this.Y() && this.Control != null)
					{
						this.Control.Width = this.ControlWidth;
					}
				}
			}
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0001E438 File Offset: 0x0001C638
		internal bool a()
		{
			if (this.b != null)
			{
				return this.b.a();
			}
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) != InheritanceAttribute.InheritedReadOnly;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0001E490 File Offset: 0x0001C690
		internal bool b()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) != InheritanceAttribute.InheritedReadOnly;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001E4D4 File Offset: 0x0001C6D4
		internal bool c()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) == InheritanceAttribute.NotInherited;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001E517 File Offset: 0x0001C717
		internal bool d()
		{
			return this.IsEnabled && !this.ag() && this.CommandType != CommandType.Label;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001E538 File Offset: 0x0001C738
		internal bool e()
		{
			if (!this.IsEnabled)
			{
				return false;
			}
			if (this.ag())
			{
				return false;
			}
			CommandType commandType = this.CommandType;
			if (commandType != CommandType.Label)
			{
				switch (commandType)
				{
				case CommandType.ComboBoxCommand:
				case CommandType.TextBoxCommand:
					return false;
				case CommandType.MdiList:
					break;
				default:
					if (commandType == CommandType.ControlContainer)
					{
						return false;
					}
					break;
				}
				return true;
			}
			return false;
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0001E57F File Offset: 0x0001C77F
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0001E587 File Offset: 0x0001C787
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				if (base.Site != null && base.Site.Name != null)
				{
					this.Name = base.Site.Name;
				}
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001E5B6 File Offset: 0x0001C7B6
		internal bool f()
		{
			return base.DesignMode && (this.CommandManager == null || !this.CommandManager.g());
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001E5DA File Offset: 0x0001C7DA
		internal void g()
		{
			if (this.Site != null && this.Site.Name.Length > 0)
			{
				this.Name = this.Site.Name;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0001E608 File Offset: 0x0001C808
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x0001E610 File Offset: 0x0001C810
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue("")]
		public string Name
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.Site != null && this.Site.Name != value && this.a.Length > 0)
					{
						this.Site.Name = value;
					}
				}
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0001E667 File Offset: 0x0001C867
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0001E66F File Offset: 0x0001C86F
		[Description("Gets or sets a value specifying whether the command is displayed in list of commands of the customize dialog")]
		[DefaultValue(true)]
		public bool ShowInCustomizeDialog
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001E678 File Offset: 0x0001C878
		internal int h()
		{
			return this.a;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001E680 File Offset: 0x0001C880
		internal void a(int A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001E692 File Offset: 0x0001C892
		internal int i()
		{
			return this.b;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001E69A File Offset: 0x0001C89A
		internal void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001E6A3 File Offset: 0x0001C8A3
		internal UICommand j()
		{
			return this.a;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001E6AB File Offset: 0x0001C8AB
		internal void b(UICommand A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001E6B4 File Offset: 0x0001C8B4
		internal bool c(UICommand A_1)
		{
			if (A_1.Commands.a == this)
			{
				return true;
			}
			if (A_1.Commands.a is UICommand)
			{
				UICommand uicommand = (UICommand)A_1.Commands.a;
				return uicommand.c(A_1);
			}
			return false;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001E700 File Offset: 0x0001C900
		public void Expand()
		{
			CommandEventArgs a_ = new CommandEventArgs(this);
			this.j(a_);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001E71C File Offset: 0x0001C91C
		public void Collapse()
		{
			CommandEventArgs a_ = new CommandEventArgs(this);
			this.k(a_);
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0001E737 File Offset: 0x0001C937
		[Browsable(false)]
		public UICommand BaseCommand
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001E73F File Offset: 0x0001C93F
		internal bool k()
		{
			if (this.b != null)
			{
				return this.b.b;
			}
			return this.b;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001E75B File Offset: 0x0001C95B
		internal void a(bool A_1)
		{
			if (this.b != null)
			{
				this.BaseCommand.b = A_1;
				return;
			}
			this.b = A_1;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001E779 File Offset: 0x0001C979
		public virtual UICommand Clone()
		{
			return this.b(true);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001E784 File Offset: 0x0001C984
		internal UICommand b(bool A_1)
		{
			UICommand uicommand = new UICommand();
			uicommand.a(this.b);
			uicommand.a = this.a;
			uicommand.b = this.b;
			uicommand.c = this.l();
			if (A_1)
			{
				uicommand.a = this.Commands.b();
			}
			else
			{
				uicommand.a = new UICommandCollection(uicommand);
			}
			uicommand.a = this.a;
			uicommand.c = this.c;
			uicommand.a = this.a;
			uicommand.a = this.a;
			uicommand.a = this.a;
			uicommand.b = this.b;
			uicommand.h = this.h;
			uicommand.a = this.a;
			uicommand.a = this.a;
			uicommand.a = this.a;
			uicommand.m = this.m;
			uicommand.c = this.c;
			uicommand.e = this.e;
			uicommand.i = this.i;
			uicommand.i = this.i;
			uicommand.j = this.j;
			uicommand.j = this.j;
			uicommand.g = this.g;
			uicommand.g = this.g;
			uicommand.h = this.h;
			uicommand.h = this.h;
			uicommand.k = this.k;
			uicommand.k = this.k;
			uicommand.l = this.l;
			uicommand.l = this.l;
			uicommand.e = this.e;
			uicommand.e = this.e;
			uicommand.f = this.f;
			uicommand.f = this.f;
			uicommand.c = this.c;
			uicommand.a = this.a;
			if (this.a != null)
			{
				uicommand.a = this.PopupSettings.a();
			}
			uicommand.a = this.a;
			if (this.a != null)
			{
				uicommand.a = new UIStateStyles(this.StateStyles);
			}
			uicommand.Tag = this.b;
			uicommand.Text = this.d;
			uicommand.p = this.p;
			uicommand.d = this.d;
			return uicommand;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001E9CC File Offset: 0x0001CBCC
		internal void c(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001E9D5 File Offset: 0x0001CBD5
		internal void a(Guid A_1, bool A_2)
		{
			if (this.c != A_2)
			{
				if (!A_2)
				{
					if (this.a != A_1)
					{
						return;
					}
				}
				else
				{
					this.a = A_1;
					this.m = this.Key;
				}
				this.c = A_2;
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001EA0C File Offset: 0x0001CC0C
		internal bool l()
		{
			if (!this.c && this.b != null)
			{
				return this.b.l();
			}
			return this.c;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001EA30 File Offset: 0x0001CC30
		internal bool m()
		{
			return this.d;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001EA38 File Offset: 0x0001CC38
		internal void d(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0001EA41 File Offset: 0x0001CC41
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0001EA6B File Offset: 0x0001CC6B
		[Localizable(true)]
		[Description("Gets or sets a String expression containing a descriptive string associated with this command.")]
		public string Description
		{
			get
			{
				if (this.b.Length <= 0 && this.b != null)
				{
					return this.b.b;
				}
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001EA74 File Offset: 0x0001CC74
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDescription()
		{
			return this.b.Length > 0;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0001EA84 File Offset: 0x0001CC84
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDescription()
		{
			this.Description = global::a.a("");
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001EA96 File Offset: 0x0001CC96
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0001EAC4 File Offset: 0x0001CCC4
		[Description("Indicates whether the command aligns towards the beginning or end of the CommandBar. ")]
		public CommandAlignment Alignment
		{
			get
			{
				if (this.f() || this.a != CommandAlignment.Default)
				{
					return this.a;
				}
				if (this.b != null)
				{
					return this.b.Alignment;
				}
				return CommandAlignment.Near;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001EADC File Offset: 0x0001CCDC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAlignment()
		{
			return this.a != CommandAlignment.Default;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001EAEA File Offset: 0x0001CCEA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAlignment()
		{
			this.Alignment = CommandAlignment.Default;
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0001EAF3 File Offset: 0x0001CCF3
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0001EB21 File Offset: 0x0001CD21
		[Description("Determines the alignment of the text on the command.")]
		public ContentAlignment TextAlignment
		{
			get
			{
				if (this.f() || this.a != ContentAlignment.Default)
				{
					return this.a;
				}
				if (this.b != null)
				{
					return this.b.TextAlignment;
				}
				return ContentAlignment.MiddleCenter;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001EB39 File Offset: 0x0001CD39
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTextAlignment()
		{
			return this.a != ContentAlignment.Default;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001EB47 File Offset: 0x0001CD47
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTextAlignment()
		{
			this.TextAlignment = ContentAlignment.Default;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0001EB50 File Offset: 0x0001CD50
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0001EB7E File Offset: 0x0001CD7E
		[Description("Determines the alignment of the image on the command.")]
		public ContentAlignment ImageAlignment
		{
			get
			{
				if (this.f() || this.b != ContentAlignment.Default)
				{
					return this.b;
				}
				if (this.b != null)
				{
					return this.b.ImageAlignment;
				}
				return ContentAlignment.MiddleCenter;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.al();
				}
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001EB96 File Offset: 0x0001CD96
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageAlignment()
		{
			return this.b != ContentAlignment.Default;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001EBA4 File Offset: 0x0001CDA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageAlignment()
		{
			this.ImageAlignment = ContentAlignment.Default;
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001EBAD File Offset: 0x0001CDAD
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0001EBDB File Offset: 0x0001CDDB
		[Description("Determines the position of text and image relative to each other. ")]
		public TextImageRelation TextImageRelation
		{
			get
			{
				if (this.f() || this.a != TextImageRelation.Default)
				{
					return this.a;
				}
				if (this.b != null)
				{
					return this.b.TextImageRelation;
				}
				return TextImageRelation.ImageBeforeText;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0001EBF3 File Offset: 0x0001CDF3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTextImageRelation()
		{
			return this.a != TextImageRelation.Default;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0001EC01 File Offset: 0x0001CE01
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTextImageRelation()
		{
			this.TextImageRelation = TextImageRelation.Default;
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0001EC0A File Offset: 0x0001CE0A
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0001EC3B File Offset: 0x0001CE3B
		[Description("Represents the size of the command")]
		public Size Size
		{
			get
			{
				if (!this.f() && this.a.IsEmpty && this.b != null)
				{
					return this.b.Size;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001EC58 File Offset: 0x0001CE58
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSize()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001EC68 File Offset: 0x0001CE68
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSize()
		{
			this.Size = Size.Empty;
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0001EC75 File Offset: 0x0001CE75
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0001ECA3 File Offset: 0x0001CEA3
		[Description("Determines whether the child command for this object can be dragged from its parent to create floating toolbars.")]
		[Localizable(false)]
		public InheritableBoolean AllowFloatingChildren
		{
			get
			{
				if (this.f() || this.a != InheritableBoolean.Default)
				{
					return this.a;
				}
				if (this.b != null)
				{
					return this.b.AllowFloatingChildren;
				}
				return InheritableBoolean.False;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001ECBB File Offset: 0x0001CEBB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAllowFloatingChildren()
		{
			return this.a != InheritableBoolean.Default;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001ECC9 File Offset: 0x0001CEC9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAllowFloatingChildren()
		{
			this.AllowFloatingChildren = InheritableBoolean.Default;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001ECD2 File Offset: 0x0001CED2
		internal Color n()
		{
			if (this.a.IsEmpty && this.b != null)
			{
				return this.b.n();
			}
			return this.a;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001ECFB File Offset: 0x0001CEFB
		internal Shortcut o()
		{
			if (!this.f && this.b != null)
			{
				return this.b.o();
			}
			return this.a;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001ED1F File Offset: 0x0001CF1F
		internal string p()
		{
			if (this.d.Length > 0)
			{
				return this.d;
			}
			if (this.b != null)
			{
				return this.b.p();
			}
			return this.d;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001ED50 File Offset: 0x0001CF50
		internal Icon q()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.b != null)
			{
				return this.b.q();
			}
			return this.a;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001ED7B File Offset: 0x0001CF7B
		internal Image r()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.b != null)
			{
				return this.b.r();
			}
			return this.a;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001EDA6 File Offset: 0x0001CFA6
		internal int s()
		{
			if (this.i != -1)
			{
				return this.i;
			}
			if (this.b != null)
			{
				return this.b.s();
			}
			return this.i;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001EDD2 File Offset: 0x0001CFD2
		internal string t()
		{
			if (this.i.Length > 0)
			{
				return this.i;
			}
			if (this.b != null)
			{
				return this.b.t();
			}
			return this.i;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001EE03 File Offset: 0x0001D003
		internal int u()
		{
			if (this.k != -1)
			{
				return this.k;
			}
			if (this.b != null)
			{
				return this.b.u();
			}
			return this.k;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001EE2F File Offset: 0x0001D02F
		internal string v()
		{
			if (this.k.Length > 0)
			{
				return this.k;
			}
			if (this.b != null)
			{
				return this.b.v();
			}
			return this.k;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001EE60 File Offset: 0x0001D060
		internal int w()
		{
			if (this.e != -1)
			{
				return this.e;
			}
			if (this.b != null)
			{
				return this.b.w();
			}
			return this.e;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001EE8C File Offset: 0x0001D08C
		internal string x()
		{
			if (this.e.Length > 0)
			{
				return this.e;
			}
			if (this.b != null)
			{
				return this.b.x();
			}
			return this.e;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001EEBD File Offset: 0x0001D0BD
		internal int y()
		{
			if (this.g != -1)
			{
				return this.g;
			}
			if (this.b != null)
			{
				return this.b.y();
			}
			return this.g;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001EEE9 File Offset: 0x0001D0E9
		internal string z()
		{
			if (this.g.Length > 0)
			{
				return this.g;
			}
			if (this.b != null)
			{
				return this.b.z();
			}
			return this.g;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001EF1A File Offset: 0x0001D11A
		internal int A()
		{
			if (this.j != -1)
			{
				return this.j;
			}
			if (this.b != null)
			{
				return this.b.A();
			}
			return this.j;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001EF46 File Offset: 0x0001D146
		internal string B()
		{
			if (this.j.Length > 0)
			{
				return this.j;
			}
			if (this.b != null)
			{
				return this.b.B();
			}
			return this.j;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001EF77 File Offset: 0x0001D177
		internal int C()
		{
			if (this.l != -1)
			{
				return this.l;
			}
			if (this.b != null)
			{
				return this.b.C();
			}
			return this.l;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001EFA3 File Offset: 0x0001D1A3
		internal string D()
		{
			if (this.l.Length > 0)
			{
				return this.l;
			}
			if (this.b != null)
			{
				return this.b.D();
			}
			return this.l;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001EFD4 File Offset: 0x0001D1D4
		internal int E()
		{
			if (this.f != -1)
			{
				return this.f;
			}
			if (this.b != null)
			{
				return this.b.E();
			}
			return this.f;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001F000 File Offset: 0x0001D200
		internal string F()
		{
			if (this.f.Length > 0)
			{
				return this.f;
			}
			if (this.b != null)
			{
				return this.b.F();
			}
			return this.f;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001F031 File Offset: 0x0001D231
		internal int G()
		{
			if (this.h != -1)
			{
				return this.h;
			}
			if (this.b != null)
			{
				return this.b.G();
			}
			return this.h;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001F05D File Offset: 0x0001D25D
		internal string H()
		{
			if (this.h.Length > 0)
			{
				return this.h;
			}
			if (this.b != null)
			{
				return this.b.H();
			}
			return this.h;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001F08E File Offset: 0x0001D28E
		internal bool I()
		{
			if (this.a == InheritableBoolean.Default)
			{
				return this.b != null && this.b.I();
			}
			return this.a == InheritableBoolean.True;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001F0BA File Offset: 0x0001D2BA
		internal CommandStyle J()
		{
			if (this.a == CommandStyle.Default && this.b != null)
			{
				return this.b.J();
			}
			return this.a;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001F0DE File Offset: 0x0001D2DE
		internal CommandAlignment K()
		{
			if (this.a != CommandAlignment.Default)
			{
				return this.a;
			}
			if (this.b != null)
			{
				return this.b.K();
			}
			return CommandAlignment.Near;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001F104 File Offset: 0x0001D304
		internal TextImageRelation L()
		{
			if (this.a == TextImageRelation.Default && this.b != null)
			{
				return this.b.L();
			}
			return this.a;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001F128 File Offset: 0x0001D328
		internal ContentAlignment M()
		{
			if (this.a != ContentAlignment.Default)
			{
				return this.a;
			}
			if (this.b != null)
			{
				return this.b.M();
			}
			return ContentAlignment.MiddleCenter;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001F14E File Offset: 0x0001D34E
		internal ContentAlignment N()
		{
			if (this.b != ContentAlignment.Default)
			{
				return this.b;
			}
			if (this.b != null)
			{
				return this.b.N();
			}
			return ContentAlignment.MiddleCenter;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001F174 File Offset: 0x0001D374
		internal Size O()
		{
			if (this.a.IsEmpty && this.b != null)
			{
				return this.b.O();
			}
			return this.a;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001F19D File Offset: 0x0001D39D
		internal bool P()
		{
			if (this.f == InheritableBoolean.Default)
			{
				return this.b != null && this.b.P();
			}
			return this.f == InheritableBoolean.True;
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0001F1C9 File Offset: 0x0001D3C9
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x0001F1F7 File Offset: 0x0001D3F7
		[Description("Determines how the command is handled when merging CommandBars")]
		[Localizable(false)]
		public CommandMergeType MergeType
		{
			get
			{
				if (this.f() || this.a != CommandMergeType.Default)
				{
					return this.a;
				}
				if (this.b != null)
				{
					return this.BaseCommand.MergeType;
				}
				return CommandMergeType.Replace;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CommandMergeType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001F226 File Offset: 0x0001D426
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMergeType()
		{
			return this.a != CommandMergeType.Default;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001F234 File Offset: 0x0001D434
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMergeType()
		{
			this.MergeType = CommandMergeType.Default;
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001F23D File Offset: 0x0001D43D
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x0001F26C File Offset: 0x0001D46C
		[Description("Determines the merge order of the command.")]
		[Localizable(true)]
		public int MergeOrder
		{
			get
			{
				if (this.f() || this.c != -1)
				{
					return this.c;
				}
				if (this.b != null)
				{
					return this.b.MergeOrder;
				}
				return 0;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
				}
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001F27E File Offset: 0x0001D47E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMergeOrder()
		{
			return this.c != -1;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001F28C File Offset: 0x0001D48C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMergeOrder()
		{
			this.MergeOrder = -1;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001F295 File Offset: 0x0001D495
		internal int Q()
		{
			return this.d;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001F29D File Offset: 0x0001D49D
		internal void c(int A_1)
		{
			this.d = A_1;
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0001F2A6 File Offset: 0x0001D4A6
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x0001F2D6 File Offset: 0x0001D4D6
		[Browsable(false)]
		[Localizable(true)]
		public string CategoryName
		{
			get
			{
				if (this.b != null)
				{
					return this.b.CategoryName;
				}
				if (this.a != null)
				{
					return this.a.CategoryName;
				}
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (this.b != null)
					{
						throw new InvalidOperationException();
					}
					this.c = value;
					this.al();
				}
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001F301 File Offset: 0x0001D501
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCategoryName()
		{
			return this.c.Length > 0;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0001F311 File Offset: 0x0001D511
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetCategoryName()
		{
			this.c = global::a.a("");
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0001F324 File Offset: 0x0001D524
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x0001F3A0 File Offset: 0x0001D5A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("Represents the category associated with this command")]
		[TypeConverter(typeof(CategoriesConverter))]
		[Editor(typeof(CategoriesEditor), typeof(UITypeEditor))]
		public UICommandCategory Category
		{
			get
			{
				if (this.a == null && this.b != null)
				{
					return this.b.Category;
				}
				if (this.a == null && this.c.Length > 0 && this.CommandManager != null && this.CommandManager.Categories.a(this.c))
				{
					return this.CommandManager.Categories[this.c];
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.b != null)
					{
						throw new InvalidOperationException();
					}
					this.a = value;
					if (value != null)
					{
						this.c = value.CategoryName;
					}
					else
					{
						this.c = global::a.a("");
					}
					this.al();
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001F3F2 File Offset: 0x0001D5F2
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0001F420 File Offset: 0x0001D620
		[Localizable(false)]
		[Description("Indicated whether the command is checked")]
		public InheritableBoolean Checked
		{
			get
			{
				if (this.f() || this.b != InheritableBoolean.Default)
				{
					return this.b;
				}
				if (this.b != null)
				{
					return this.b.Checked;
				}
				return InheritableBoolean.False;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.al();
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001F438 File Offset: 0x0001D638
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0001F464 File Offset: 0x0001D664
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsChecked
		{
			get
			{
				if (this.b == InheritableBoolean.Default)
				{
					return this.b != null && this.b.IsChecked;
				}
				return this.b == InheritableBoolean.True;
			}
			set
			{
				if (value != this.IsChecked)
				{
					if (value)
					{
						this.Checked = InheritableBoolean.True;
						return;
					}
					this.Checked = InheritableBoolean.False;
				}
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001F481 File Offset: 0x0001D681
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeChecked()
		{
			return this.b != InheritableBoolean.Default;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001F48F File Offset: 0x0001D68F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetChecked()
		{
			this.Checked = InheritableBoolean.Default;
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001F498 File Offset: 0x0001D698
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001F4BC File Offset: 0x0001D6BC
		[Description("Specifies whether the assigned Control can recieve the input focus.")]
		public InheritableBoolean IsEditableControl
		{
			get
			{
				if (this.c == InheritableBoolean.Default && this.b != null)
				{
					return this.b.IsEditableControl;
				}
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001F4C5 File Offset: 0x0001D6C5
		internal bool R()
		{
			return this.IsEditableControl != InheritableBoolean.False;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001F4D3 File Offset: 0x0001D6D3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeIsEditableControl()
		{
			return this.c != InheritableBoolean.Default;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001F4E1 File Offset: 0x0001D6E1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetIsEditableControl()
		{
			this.IsEditableControl = InheritableBoolean.Default;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0001F4EC File Offset: 0x0001D6EC
		internal Control S()
		{
			if (this.CommandManager == null)
			{
				return this.a;
			}
			Control control = null;
			if (this.b != null && this.b.a != null)
			{
				if (this.b.a.ContainsKey(this))
				{
					control = (Control)this.b.a[this];
				}
			}
			else if (this.a != null && this.a.ContainsKey(this))
			{
				control = (Control)this.a[this];
			}
			if (control != null)
			{
				return control;
			}
			if (this.a == null && this.b != null)
			{
				return this.b.a;
			}
			return this.a;
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0001F59C File Offset: 0x0001D79C
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0001F600 File Offset: 0x0001D800
		[Description("Represents the System.Windows.Forms.Control associated with this command.")]
		[Editor(typeof(ControlEditor), typeof(UITypeEditor))]
		public Control Control
		{
			get
			{
				if (this.CommandManager == null)
				{
					return this.a;
				}
				Control control;
				if (this.b != null)
				{
					control = this.b.h(this);
				}
				else
				{
					control = this.h(this);
				}
				if (control != null)
				{
					return control;
				}
				if (this.a == null && this.b != null)
				{
					return this.b.Control;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.a != null)
					{
						this.a.Width = this.ControlWidth;
					}
					if (this.CommandType == CommandType.ControlContainer || this.CommandType == CommandType.ControlPopup)
					{
						this.al();
					}
				}
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001F64F File Offset: 0x0001D84F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControl()
		{
			return (this.CommandType == CommandType.ControlContainer || this.CommandType == CommandType.ControlPopup) && this.Control != null;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001F66F File Offset: 0x0001D86F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControl()
		{
			if (this.ShouldSerializeControl())
			{
				this.Control = null;
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0001F680 File Offset: 0x0001D880
		protected override void Dispose(bool disposing)
		{
			if (base.Container != null)
			{
				base.Container.Remove(this);
			}
			if (this.a != null)
			{
				this.a.f();
				for (int i = 0; i < this.a.Count; i++)
				{
					UICommand uicommand = this.a[i];
					uicommand.T();
				}
			}
			CommandEventArgs a_ = new CommandEventArgs(this);
			this.i(a_);
			if (this.a != null)
			{
				foreach (object obj in this.a.Values)
				{
					Control control = (Control)obj;
					control.Dispose();
				}
			}
			if (this.a != null && (this.CommandManager == null || !this.CommandManager.g))
			{
				this.a.Dispose();
				this.a = null;
			}
			this.U();
			this.b = null;
			this.a = null;
			base.Events.Dispose();
			base.Dispose(disposing);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001F7A0 File Offset: 0x0001D9A0
		internal void T()
		{
			if (base.Container != null)
			{
				base.Container.Remove(this);
			}
			this.U();
			if (this.a != null)
			{
				this.a.f();
				for (int i = 0; i < this.a.Count; i++)
				{
					UICommand uicommand = this.a[i];
					uicommand.T();
				}
			}
			this.b = null;
			if (this.a != null)
			{
				foreach (object obj in this.a.Values)
				{
					Control control = (Control)obj;
					control.Dispose();
				}
			}
			if (this.a != null && (this.CommandManager == null || !this.CommandManager.g))
			{
				this.a.Dispose();
				this.a = null;
			}
			this.a = null;
			base.Events.Dispose();
			base.Dispose();
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001F8AC File Offset: 0x0001DAAC
		public new void Dispose()
		{
			if (this.l())
			{
				return;
			}
			if (base.Container != null)
			{
				base.Container.Remove(this);
			}
			this.U();
			if (this.a != null)
			{
				this.a.f();
				for (int i = 0; i < this.a.Count; i++)
				{
					UICommand uicommand = this.a[i];
					uicommand.T();
				}
			}
			if (this.a != null)
			{
				foreach (object obj in this.a.Values)
				{
					Control control = (Control)obj;
					control.Dispose();
				}
			}
			CommandEventArgs a_ = new CommandEventArgs(this);
			this.i(a_);
			if (this.a != null && (this.CommandManager == null || !this.CommandManager.g))
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = null;
			this.a = null;
			base.Events.Dispose();
			base.Dispose();
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001F9D4 File Offset: 0x0001DBD4
		private void U()
		{
			if (this.b != null)
			{
				this.b.b(new EventHandler(this.e));
				this.b.ControlValueChanged -= this.d;
				this.b.h(new CommandEventHandler(this.c));
				this.b.b(new CommandEventHandler(this.f));
				this.b.d(new CommandEventHandler(this.g));
				this.b.p(new CommandEventHandler(this.h));
				this.b.n(new CommandEventHandler(this.i));
				this.b.b(new CommandClosingEventHandler(this.a));
				this.b.d(new JNSCJ(this.b));
				this.b.b(new JNSCJ(this.a));
				this.b.r(new CommandEventHandler(this.j));
				this.b.f(new CommandEventHandler(this.e));
				this.b.j(new CommandEventHandler(this.b));
				this.b.l(new CommandEventHandler(this.a));
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001FB2E File Offset: 0x0001DD2E
		internal void V()
		{
			if (this.a != null)
			{
				this.Shortcut = (Shortcut)this.a;
				this.a = null;
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001FB50 File Offset: 0x0001DD50
		internal void W()
		{
			this.b = InheritableBoolean.Default;
			this.Commands.c();
			this.a = CommandStyle.Default;
			this.b = global::a.a("");
			this.i = -1;
			this.i = global::a.a("");
			this.j = -1;
			this.j = global::a.a("");
			this.g = -1;
			this.g = global::a.a("");
			this.h = 1;
			this.h = global::a.a("");
			this.e = -1;
			this.e = global::a.a("");
			this.f = -1;
			this.f = global::a.a("");
			this.k = -1;
			this.k = global::a.a("");
			this.l = -1;
			this.l = global::a.a("");
			this.a = null;
			this.a = null;
			this.Shortcut = Shortcut.None;
			this.Text = global::a.a("");
			this.p = global::a.a("");
			this.d = InheritableBoolean.Default;
			this.e = InheritableBoolean.Default;
			this.h = InheritableBoolean.Default;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001FC88 File Offset: 0x0001DE88
		public TextBox GetTextBox()
		{
			if (this.CommandType == CommandType.TextBoxCommand)
			{
				return (TextBox)this.Control;
			}
			return null;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001FCA0 File Offset: 0x0001DEA0
		public UIComboBox GetUIComboBox()
		{
			if (this.CommandType == CommandType.ComboBoxCommand)
			{
				return (UIComboBox)this.Control;
			}
			return null;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001FCB8 File Offset: 0x0001DEB8
		public UIFontPicker GetUIFontPicker()
		{
			if (this.CommandType == CommandType.FontPickerCommand)
			{
				return (UIFontPicker)this.Control;
			}
			return null;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001FCD0 File Offset: 0x0001DED0
		public UIColorPicker GetUIColorPicker()
		{
			if (this.CommandType == CommandType.ColorPickerCommand)
			{
				return (UIColorPicker)this.Control;
			}
			return null;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0001FCE8 File Offset: 0x0001DEE8
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x0001FD14 File Offset: 0x0001DF14
		[Description("Specifies how the command will be drawn on a UICommandBar.")]
		[Localizable(false)]
		public CommandStyle CommandStyle
		{
			get
			{
				if (!this.f() && this.a == CommandStyle.Default && this.b != null)
				{
					return this.b.CommandStyle;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CommandStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001FD49 File Offset: 0x0001DF49
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCommandStyle()
		{
			return this.a != CommandStyle.Default;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001FD57 File Offset: 0x0001DF57
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetCommandStyle()
		{
			this.CommandStyle = CommandStyle.Default;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001FD60 File Offset: 0x0001DF60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsParent
		{
			get
			{
				if (!this.e)
				{
					return false;
				}
				if (this.Commands.Count > 0)
				{
					return true;
				}
				if ((this.CommandType == CommandType.ColorPickerCommand || this.CommandType == CommandType.ControlPopup) && this.Control != null)
				{
					return true;
				}
				if (this.CommandType == CommandType.MdiList && this.CommandManager != null)
				{
					Form form = this.CommandManager.z();
					if (form != null && form.MdiChildren.Length > 0)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001FDD4 File Offset: 0x0001DFD4
		private Control d(UICommand A_1)
		{
			TextBox textBox = new TextBox();
			textBox.Width = this.ControlWidth;
			textBox.AcceptsReturn = true;
			if (this.a == null)
			{
				this.a = new Hashtable();
			}
			this.a.Add(A_1, textBox);
			if (A_1.b != null && this.ControlValue != null)
			{
				textBox.Text = (string)this.ControlValue;
			}
			textBox.TextChanged += this.c;
			textBox.TabStop = false;
			return textBox;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001FE58 File Offset: 0x0001E058
		private Control e(UICommand A_1)
		{
			UIColorPicker uicolorPicker = new UIColorPicker();
			uicolorPicker.BorderStyle = BorderStyle.None;
			uicolorPicker.BackColor = Color.Transparent;
			if (this.a == null)
			{
				this.a = new Hashtable();
			}
			this.a.Add(A_1, uicolorPicker);
			if (A_1.b != null && this.ControlValue != null)
			{
				uicolorPicker.SelectedColor = (Color)this.ControlValue;
			}
			uicolorPicker.SelectedColorChanged += this.b;
			uicolorPicker.TabStop = false;
			return uicolorPicker;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001FED8 File Offset: 0x0001E0D8
		private UIFontPicker f(UICommand A_1)
		{
			UIFontPicker uifontPicker = new UIFontPicker();
			uifontPicker.Width = this.ControlWidth;
			uifontPicker.a = false;
			if (this.a == null)
			{
				this.a = new Hashtable();
			}
			this.a.Add(A_1, uifontPicker);
			if (A_1.b != null && this.ControlValue != null)
			{
				uifontPicker.SelectedValue = this.ControlValue;
			}
			uifontPicker.HoverMode = HoverMode.Highlight;
			uifontPicker.BorderStyle = BorderStyle.None;
			uifontPicker.TabStop = false;
			uifontPicker.SelectedValueChanged += this.a;
			return uifontPicker;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001FF64 File Offset: 0x0001E164
		private UIComboBox g(UICommand A_1)
		{
			UIComboBox uicomboBox;
			if (A_1.BaseCommand == null)
			{
				uicomboBox = new UIComboBox();
			}
			else
			{
				UIComboBox uicomboBox2 = A_1.BaseCommand.GetUIComboBox();
				if (uicomboBox2.d() == null)
				{
					uicomboBox = new UIComboBox(uicomboBox2.Items);
				}
				else
				{
					uicomboBox = new UIComboBox();
					uicomboBox.a(uicomboBox2.d());
				}
			}
			uicomboBox.Width = this.ControlWidth;
			uicomboBox.a = false;
			uicomboBox.HoverMode = HoverMode.Highlight;
			uicomboBox.BorderStyle = BorderStyle.None;
			if (this.a == null)
			{
				this.a = new Hashtable();
			}
			this.a.Add(A_1, uicomboBox);
			if (A_1.b != null && this.ControlValue != null)
			{
				uicomboBox.SelectedValue = this.ControlValue;
			}
			uicomboBox.SelectedValueChanged += this.d;
			uicomboBox.TabStop = false;
			return uicomboBox;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00020030 File Offset: 0x0001E230
		internal bool X()
		{
			switch (this.CommandType)
			{
			case CommandType.Command:
			case CommandType.ToggleButton:
			case CommandType.MdiList:
			case CommandType.ColorPickerCommand:
			case CommandType.ControlPopup:
				return true;
			}
			return false;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00020078 File Offset: 0x0001E278
		internal bool Y()
		{
			switch (this.CommandType)
			{
			case CommandType.ComboBoxCommand:
			case CommandType.TextBoxCommand:
			case CommandType.FontPickerCommand:
			case CommandType.ControlContainer:
				if (this.Control != null)
				{
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x000200B9 File Offset: 0x0001E2B9
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x000200D8 File Offset: 0x0001E2D8
		[Description("Specifies the behaviour of this command.")]
		public CommandType CommandType
		{
			get
			{
				if (this.b != null)
				{
					return this.b.CommandType;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CommandType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.BaseCommand != null)
				{
					throw new InvalidOperationException(global::a.a("ᒲᓜᒉᓗᓘᓝᒉᓙᓘᓜᓜᓒᓋᓕᓎᒉᓝᓘᒉᓖᓘᓍᓒᓏᓢᒉᓝᓑᓎᒉᓝᓢᓙᓎᒉᓘᓏᒉᓊᒉᓍᓎᓛᓒᓟᓎᓍᒉᓌᓘᓖᓖᓊᓗᓍ"));
				}
				if (this.a != value)
				{
					this.Z();
					this.a = value;
					switch (this.CommandType)
					{
					case CommandType.Command:
					case CommandType.ToggleButton:
					case CommandType.Separator:
						this.a = null;
						break;
					case CommandType.ComboBoxCommand:
						this.c = InheritableBoolean.True;
						break;
					case CommandType.MdiList:
						this.a = null;
						break;
					case CommandType.TextBoxCommand:
						this.c = InheritableBoolean.True;
						break;
					case CommandType.FontPickerCommand:
						this.c = InheritableBoolean.True;
						break;
					case CommandType.ColorPickerCommand:
						this.c = InheritableBoolean.False;
						break;
					}
					if ((this.Y() || this.CommandType == CommandType.ControlPopup) && this.Control != null)
					{
						this.Control.Width = this.n;
					}
					this.al();
				}
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x000201D4 File Offset: 0x0001E3D4
		private Control h(UICommand A_1)
		{
			if (this.a != null && this.a.ContainsKey(A_1))
			{
				return (Control)this.a[A_1];
			}
			switch (this.CommandType)
			{
			case CommandType.ComboBoxCommand:
				return this.g(A_1);
			case CommandType.TextBoxCommand:
				return this.d(A_1);
			case CommandType.FontPickerCommand:
				return this.f(A_1);
			case CommandType.ColorPickerCommand:
				return this.e(A_1);
			}
			return null;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00020250 File Offset: 0x0001E450
		private void Z()
		{
			if (this.a != null)
			{
				foreach (object key in this.a.Keys)
				{
					Control control = (Control)this.a[key];
					switch (this.CommandType)
					{
					case CommandType.ComboBoxCommand:
					{
						UIComboBox uicomboBox = (UIComboBox)control;
						uicomboBox.SelectedValueChanged -= this.d;
						uicomboBox.Dispose();
						break;
					}
					case CommandType.TextBoxCommand:
					{
						TextBox textBox = (TextBox)control;
						textBox.TextChanged -= this.c;
						textBox.Dispose();
						break;
					}
					case CommandType.FontPickerCommand:
					{
						UIFontPicker uifontPicker = (UIFontPicker)control;
						uifontPicker.SelectedValueChanged -= this.a;
						uifontPicker.Dispose();
						break;
					}
					case CommandType.ColorPickerCommand:
					{
						UIColorPicker uicolorPicker = (UIColorPicker)control;
						uicolorPicker.SelectedColorChanged -= this.b;
						uicolorPicker.Dispose();
						break;
					}
					}
				}
				this.a.Clear();
				this.a = null;
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0002039C File Offset: 0x0001E59C
		private void a(Control A_1)
		{
			Form form = JNSBD.a(A_1);
			if (form != null)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					form.ActiveControl = null;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x000203E0 File Offset: 0x0001E5E0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				UIFontPicker uifontPicker = (UIFontPicker)A_1;
				if (uifontPicker.ContainsFocus)
				{
					this.a(uifontPicker);
				}
				object selectedValue = uifontPicker.SelectedValue;
				foreach (object key in this.a.Keys)
				{
					UIFontPicker uifontPicker2 = (UIFontPicker)this.a[key];
					uifontPicker2.SelectedValueChanged -= this.a;
					uifontPicker2.SelectedValue = selectedValue;
					uifontPicker2.SelectedValueChanged += this.a;
				}
			}
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			this.OnControlValueChanged(commandEventArgs);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x000204B0 File Offset: 0x0001E6B0
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				UIColorPicker uicolorPicker = (UIColorPicker)A_1;
				if (uicolorPicker.ContainsFocus)
				{
					this.a(uicolorPicker);
				}
				Color selectedColor = uicolorPicker.SelectedColor;
				foreach (object key in this.a.Keys)
				{
					UIColorPicker uicolorPicker2 = (UIColorPicker)this.a[key];
					uicolorPicker2.SelectedColorChanged -= this.b;
					uicolorPicker2.SelectedColor = selectedColor;
					uicolorPicker2.SelectedColorChanged += this.b;
				}
			}
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			this.OnControlValueChanged(commandEventArgs);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00020580 File Offset: 0x0001E780
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				TextBox textBox = (TextBox)A_1;
				string text = textBox.Text;
				foreach (object key in this.a.Keys)
				{
					TextBox textBox2 = (TextBox)this.a[key];
					textBox2.TextChanged -= this.c;
					textBox2.Text = text;
					textBox2.TextChanged += this.c;
				}
			}
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			this.OnControlValueChanged(commandEventArgs);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00020640 File Offset: 0x0001E840
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				UIComboBox uicomboBox = (UIComboBox)A_1;
				if (uicomboBox.ContainsFocus)
				{
					this.a(uicomboBox);
				}
				object selectedValue = uicomboBox.SelectedValue;
				foreach (object key in this.a.Keys)
				{
					UIComboBox uicomboBox2 = (UIComboBox)this.a[key];
					uicomboBox2.SelectedValueChanged -= this.d;
					uicomboBox2.SelectedValue = selectedValue;
					uicomboBox2.SelectedValueChanged += this.d;
				}
			}
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			this.OnControlValueChanged(commandEventArgs);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00020710 File Offset: 0x0001E910
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCommandType()
		{
			return this.a != CommandType.Command;
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0002071E File Offset: 0x0001E91E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetCommandType()
		{
			this.CommandType = CommandType.Command;
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00020727 File Offset: 0x0001E927
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x0002075C File Offset: 0x0001E95C
		[Description("Represents the text displayed for this command.")]
		[Localizable(true)]
		public string Text
		{
			get
			{
				if (!this.f() && this.d.Length <= 0 && this.b != null)
				{
					return this.b.Text;
				}
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					try
					{
						this.d = value;
						int num = this.d.IndexOf('&');
						if (num != -1)
						{
							if (num < this.d.Length - 1)
							{
								this.e(true);
								this.a = this.d[num + 1];
							}
						}
						else
						{
							this.e(false);
						}
						this.al();
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000207E0 File Offset: 0x0001E9E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeText()
		{
			return this.d.Length > 0;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000207F0 File Offset: 0x0001E9F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetText()
		{
			this.Text = global::a.a("");
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00020802 File Offset: 0x0001EA02
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0002082E File Offset: 0x0001EA2E
		[Localizable(true)]
		[Description("The icon that is displayed on the UICommand.")]
		public Icon Icon
		{
			get
			{
				if (!this.f() && this.a == null && this.b != null)
				{
					return this.b.Icon;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00020846 File Offset: 0x0001EA46
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeIcon()
		{
			return this.a != null;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00020854 File Offset: 0x0001EA54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetIcon()
		{
			this.Icon = null;
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0002085D File Offset: 0x0001EA5D
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x0002088A File Offset: 0x0001EA8A
		[Description("Represents the image list index value of the image displayed by the command.")]
		[Localizable(true)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int ImageIndex
		{
			get
			{
				if (!this.f() && this.e == -1 && this.b != null)
				{
					return this.b.ImageIndex;
				}
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					this.e = global::a.a("");
					this.al();
				}
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000208B2 File Offset: 0x0001EAB2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageIndex()
		{
			return this.e != -1;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000208C0 File Offset: 0x0001EAC0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageIndex()
		{
			this.ImageIndex = -1;
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x000208C9 File Offset: 0x0001EAC9
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x000208FA File Offset: 0x0001EAFA
		[Description("Represents the key accessor for the image in the ImageList displayed on the command.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Localizable(true)]
		public string ImageKey
		{
			get
			{
				if (!this.f() && this.e.Length == 0 && this.b != null)
				{
					return this.b.ImageKey;
				}
				return this.e;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.e != value)
				{
					this.e = value;
					this.e = -1;
					this.al();
				}
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0002092D File Offset: 0x0001EB2D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageKey()
		{
			return this.e.Length > 0;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0002093D File Offset: 0x0001EB3D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageKey()
		{
			this.ImageKey = global::a.a("");
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0002094F File Offset: 0x0001EB4F
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x0002097C File Offset: 0x0001EB7C
		[Localizable(true)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Description("Represents the image list index value of the image displayed by the command when it is in large icons view.")]
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		public int LargeImageIndex
		{
			get
			{
				if (!this.f() && this.f == -1 && this.b != null)
				{
					return this.b.LargeImageIndex;
				}
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					this.f = global::a.a("");
					this.al();
				}
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000209A4 File Offset: 0x0001EBA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeImageIndex()
		{
			return this.f != -1;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000209B2 File Offset: 0x0001EBB2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeImageIndex()
		{
			this.LargeImageIndex = -1;
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x000209BB File Offset: 0x0001EBBB
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x000209EC File Offset: 0x0001EBEC
		[Localizable(true)]
		[Description("Represents the key accessor for the image in the ImageList displayed by the command when it is in large icons view.")]
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		public string LargeImageKey
		{
			get
			{
				if (!this.f() && this.f.Length == 0 && this.b != null)
				{
					return this.b.LargeImageKey;
				}
				return this.f;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.f != value)
				{
					this.f = value;
					this.f = -1;
					this.al();
				}
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00020A1F File Offset: 0x0001EC1F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeImageKey()
		{
			return this.f.Length > 0;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00020A2F File Offset: 0x0001EC2F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeImageKey()
		{
			this.LargeImageKey = global::a.a("");
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00020A41 File Offset: 0x0001EC41
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x00020A6E File Offset: 0x0001EC6E
		[Localizable(true)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Description("Represents the image list index value of the image displayed by the command when the mouse is over it.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int HotImageIndex
		{
			get
			{
				if (!this.f() && this.g == -1 && this.b != null)
				{
					return this.b.HotImageIndex;
				}
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					this.g = global::a.a("");
					this.al();
				}
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00020A96 File Offset: 0x0001EC96
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHotImageIndex()
		{
			return this.g != -1;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00020AA4 File Offset: 0x0001ECA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHotImageIndex()
		{
			this.HotImageIndex = -1;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00020AAD File Offset: 0x0001ECAD
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x00020ADE File Offset: 0x0001ECDE
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Description("Represents the key accessor for the image in the ImageList displayed by the command when the mouse is over it.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Localizable(true)]
		public string HotImageKey
		{
			get
			{
				if (!this.f() && this.g.Length == 0 && this.b != null)
				{
					return this.b.HotImageKey;
				}
				return this.g;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.g != value)
				{
					this.g = value;
					this.g = -1;
					this.al();
				}
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00020B11 File Offset: 0x0001ED11
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHotImageKey()
		{
			return this.g.Length > 0;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00020B21 File Offset: 0x0001ED21
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHotImageKey()
		{
			this.HotImageKey = global::a.a("");
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00020B33 File Offset: 0x0001ED33
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x00020B60 File Offset: 0x0001ED60
		[Description("Represents the image list index value of the image displayed by the command when it is in large icons view and the mouse is over it.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		[Localizable(true)]
		public int LargeHotImageIndex
		{
			get
			{
				if (!this.f() && this.h == -1 && this.b != null)
				{
					return this.b.LargeHotImageIndex;
				}
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.h = global::a.a("");
					this.al();
				}
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00020B88 File Offset: 0x0001ED88
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeHotImageIndex()
		{
			return this.h != -1;
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00020B96 File Offset: 0x0001ED96
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeHotImageIndex()
		{
			this.LargeHotImageIndex = -1;
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00020B9F File Offset: 0x0001ED9F
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x00020BD0 File Offset: 0x0001EDD0
		[Localizable(true)]
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		[Description("Represents the key accessor for the image in the ImageList displayed by the command when it is in large icons view and the mouse is over it.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		public string LargeHotImageKey
		{
			get
			{
				if (!this.f() && this.h.Length == 0 && this.b != null)
				{
					return this.b.LargeHotImageKey;
				}
				return this.h;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.h != value)
				{
					this.h = value;
					this.h = -1;
					this.al();
				}
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00020C03 File Offset: 0x0001EE03
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeHotImageKey()
		{
			return this.h.Length > 0;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00020C13 File Offset: 0x0001EE13
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeHotImageKey()
		{
			this.LargeHotImageKey = global::a.a("");
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00020C25 File Offset: 0x0001EE25
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00020C52 File Offset: 0x0001EE52
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Localizable(true)]
		[Description("Represents the image list index value of the image displayed by the command when it is disabled.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		public int DisabledImageIndex
		{
			get
			{
				if (!this.f() && this.i == -1 && this.b != null)
				{
					return this.b.DisabledImageIndex;
				}
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					this.i = value;
					this.i = global::a.a("");
					this.al();
				}
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00020C7A File Offset: 0x0001EE7A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDisabledImageIndex()
		{
			return this.i != -1;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00020C88 File Offset: 0x0001EE88
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDisabledImageIndex()
		{
			this.DisabledImageIndex = -1;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x00020C91 File Offset: 0x0001EE91
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x00020CC2 File Offset: 0x0001EEC2
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Description("Represents the key accessor for the image in the ImageList displayed by the command when it is disabled.")]
		[Localizable(true)]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		public string DisabledImageKey
		{
			get
			{
				if (!this.f() && this.i.Length == 0 && this.b != null)
				{
					return this.b.DisabledImageKey;
				}
				return this.i;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.i != value)
				{
					this.i = value;
					this.i = -1;
					this.al();
				}
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00020CF5 File Offset: 0x0001EEF5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDisabledImageKey()
		{
			return this.i.Length > 0;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00020D05 File Offset: 0x0001EF05
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDisabledImageKey()
		{
			this.DisabledImageKey = global::a.a("");
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x00020D17 File Offset: 0x0001EF17
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x00020D44 File Offset: 0x0001EF44
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Localizable(true)]
		[Description("Represents the image list index value of the image displayed by the command when it is in large icons view and disabled.")]
		public int LargeDisabledImageIndex
		{
			get
			{
				if (!this.f() && this.j == -1 && this.b != null)
				{
					return this.b.LargeDisabledImageIndex;
				}
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					this.j = value;
					this.j = global::a.a("");
					this.al();
				}
			}
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00020D6C File Offset: 0x0001EF6C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeDisabledImageIndex()
		{
			return this.j != -1;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00020D7A File Offset: 0x0001EF7A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeDisabledImageIndex()
		{
			this.LargeDisabledImageIndex = -1;
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x00020D83 File Offset: 0x0001EF83
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x00020DB4 File Offset: 0x0001EFB4
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Description("Represents the key accessor for the image in the ImageList on the command when it is in large icons view and disabled.")]
		[Localizable(true)]
		public string LargeDisabledImageKey
		{
			get
			{
				if (!this.f() && this.j.Length == 0 && this.b != null)
				{
					return this.b.LargeDisabledImageKey;
				}
				return this.j;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.j != value)
				{
					this.j = value;
					this.j = -1;
					this.al();
				}
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00020DE7 File Offset: 0x0001EFE7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeDisabledImageKey()
		{
			return this.j.Length > 0;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00020DF7 File Offset: 0x0001EFF7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeDisabledImageKey()
		{
			this.LargeDisabledImageKey = global::a.a("");
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00020E09 File Offset: 0x0001F009
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x00020E36 File Offset: 0x0001F036
		[Description("The image list index value of the image displayed by the UICommand when it is selected.")]
		[Localizable(true)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int SelectedImageIndex
		{
			get
			{
				if (!this.f() && this.k == -1 && this.b != null)
				{
					return this.b.SelectedImageIndex;
				}
				return this.k;
			}
			set
			{
				if (this.k != value)
				{
					this.k = value;
					this.k = global::a.a("");
					this.al();
				}
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00020E5E File Offset: 0x0001F05E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedImageIndex()
		{
			return this.k != -1;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00020E6C File Offset: 0x0001F06C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedImageIndex()
		{
			this.SelectedImageIndex = -1;
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00020E75 File Offset: 0x0001F075
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x00020EA6 File Offset: 0x0001F0A6
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Description("The key accessor for the image in the ImageList displayed by the UICommand when it is selected.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Localizable(true)]
		public string SelectedImageKey
		{
			get
			{
				if (!this.f() && this.k.Length == 0 && this.b != null)
				{
					return this.b.SelectedImageKey;
				}
				return this.k;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.k != value)
				{
					this.k = value;
					this.k = -1;
					this.al();
				}
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00020ED9 File Offset: 0x0001F0D9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedImageKey()
		{
			return this.k.Length > 0;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00020EE9 File Offset: 0x0001F0E9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedImageKey()
		{
			this.SelectedImageKey = global::a.a("");
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00020EFB File Offset: 0x0001F0FB
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x00020F28 File Offset: 0x0001F128
		[Description("The image list index value of the image displayed by the UICommand when it is in large icons view and the command is selected.")]
		[Localizable(true)]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		public int LargeSelectedImageIndex
		{
			get
			{
				if (!this.f() && this.l == -1 && this.b != null)
				{
					return this.b.LargeSelectedImageIndex;
				}
				return this.l;
			}
			set
			{
				if (this.l != value)
				{
					this.l = value;
					this.l = global::a.a("");
					this.al();
				}
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00020F50 File Offset: 0x0001F150
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeSelectedImageIndex()
		{
			return this.l != -1;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00020F5E File Offset: 0x0001F15E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeSelectedImageIndex()
		{
			this.LargeSelectedImageIndex = -1;
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00020F67 File Offset: 0x0001F167
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x00020F98 File Offset: 0x0001F198
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		[Description("The key accessor for the image in the ImageList displayed by the UICommand when it is in large icons view and the command is selected.")]
		[Localizable(true)]
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		public string LargeSelectedImageKey
		{
			get
			{
				if (!this.f() && this.l.Length == 0 && this.b != null)
				{
					return this.b.LargeSelectedImageKey;
				}
				return this.l;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.l != value)
				{
					this.l = value;
					this.l = -1;
					this.al();
				}
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00020FCB File Offset: 0x0001F1CB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLargeSelectedImageKey()
		{
			return this.l.Length > 0;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00020FDB File Offset: 0x0001F1DB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLargeSelectedImageKey()
		{
			this.LargeSelectedImageKey = global::a.a("");
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00020FED File Offset: 0x0001F1ED
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x00021011 File Offset: 0x0001F211
		[DefaultValue(-1)]
		[Description("Represents the number of days the command could pass without being clicked before it became infrequent.")]
		[Localizable(true)]
		public int DaysForInfrequency
		{
			get
			{
				if (!this.f() && this.b != null)
				{
					return this.b.DaysForInfrequency;
				}
				return this.m;
			}
			set
			{
				if (this.DaysForInfrequency != value)
				{
					if (this.b != null)
					{
						this.b.DaysForInfrequency = value;
						return;
					}
					this.m = value;
				}
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00021038 File Offset: 0x0001F238
		internal int aa()
		{
			if (this.b != null)
			{
				return this.b.aa();
			}
			if (this.m != -1)
			{
				return this.m;
			}
			if (this.CommandManager != null)
			{
				return this.CommandManager.DaysForInfrequency;
			}
			return 0;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x00021073 File Offset: 0x0001F273
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x000210A4 File Offset: 0x0001F2A4
		[Localizable(true)]
		[Description("Represents the Color in the image that will be replaced for the selected color of the UIColorPicker control associated with the command")]
		public Color ImageReplaceableColor
		{
			get
			{
				if (!this.f() && this.a.IsEmpty && this.b != null)
				{
					return this.b.a;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x000210C1 File Offset: 0x0001F2C1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageReplaceableColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000210D1 File Offset: 0x0001F2D1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageReplaceableColor()
		{
			this.ImageReplaceableColor = Color.Empty;
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x000210DE File Offset: 0x0001F2DE
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0002110A File Offset: 0x0001F30A
		[Localizable(true)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[Description("The image that is displayed on the UICommand.")]
		public Image Image
		{
			get
			{
				if (!this.f() && this.a == null && this.b != null)
				{
					return this.b.Image;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00021122 File Offset: 0x0001F322
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImage()
		{
			return this.a != null;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00021130 File Offset: 0x0001F330
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImage()
		{
			this.Image = null;
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x00021139 File Offset: 0x0001F339
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x00021160 File Offset: 0x0001F360
		[Description("Represents the key used to identify an object in a collection")]
		public string Key
		{
			get
			{
				if (this.b != null && this.CommandType != CommandType.Separator)
				{
					return this.b.Key;
				}
				return this.m;
			}
			set
			{
				if (this.Key != value)
				{
					if (this.b != null && this.CommandType != CommandType.Separator)
					{
						throw new InvalidOperationException();
					}
					if (value.Length <= 0)
					{
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒬᓘᓖᓖᓊᓗᓍᒉᒴᓎᓢᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓋᓕᓊᓗᓔᒗ"));
					}
					this.m = value;
				}
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x000211B3 File Offset: 0x0001F3B3
		internal string ab()
		{
			if (this.n.Length > 0)
			{
				return this.n;
			}
			if (this.b != null)
			{
				return this.b.ab();
			}
			return this.n;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000211E4 File Offset: 0x0001F3E4
		internal void a(string A_1)
		{
			this.n = A_1;
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x000211ED File Offset: 0x0001F3ED
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the format styles used to draw the command in its different states.")]
		public UIStateStyles StateStyles
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIStateStyles(this);
				}
				return this.a;
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00021209 File Offset: 0x0001F409
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeStateStyles()
		{
			return this.a != null;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00021217 File Offset: 0x0001F417
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetStateStyles()
		{
			if (this.ShouldSerializeStateStyles())
			{
				this.a = null;
				this.al();
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00021230 File Offset: 0x0001F430
		internal UIStateStyles ac()
		{
			if (this.b != null)
			{
				UIStateStyles uistateStyles = this.BaseCommand.StateStyles;
				if (this.a != null)
				{
					uistateStyles = uistateStyles.a(this.StateStyles);
				}
				return uistateStyles;
			}
			return this.StateStyles;
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0002126E File Offset: 0x0001F46E
		[Description("Represents the format style properties used to draw the popup window that contains the child commands.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIPopupSettings PopupSettings
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIPopupSettings(this);
				}
				return this.a;
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0002128A File Offset: 0x0001F48A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializePopupSettings()
		{
			return this.a != null;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00021298 File Offset: 0x0001F498
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetPopupSettings()
		{
			if (this.ShouldSerializePopupSettings())
			{
				this.a = null;
				this.al();
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x000212B0 File Offset: 0x0001F4B0
		internal UIPopupSettings ad()
		{
			if (this.b != null)
			{
				UIPopupSettings uipopupSettings = this.BaseCommand.PopupSettings;
				if (this.a != null)
				{
					uipopupSettings = uipopupSettings.a(this.PopupSettings, this.StateStyles);
				}
				return uipopupSettings;
			}
			return this.PopupSettings;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x000212F4 File Offset: 0x0001F4F4
		internal void a(UICommandCollection A_1)
		{
			if (this.a != null)
			{
				this.a.g();
			}
			this.a = A_1;
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00021310 File Offset: 0x0001F510
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public UICommandCollection Commands
		{
			get
			{
				if (this.b != null)
				{
					return this.b.Commands;
				}
				if (this.a == null)
				{
					this.a = new UICommandCollection(this);
				}
				return this.a;
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00021340 File Offset: 0x0001F540
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCommands()
		{
			return this.b == null;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0002134B File Offset: 0x0001F54B
		internal object ae()
		{
			return this.a;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00021353 File Offset: 0x0001F553
		internal void a(object A_1)
		{
			if (this.a != null)
			{
				return;
			}
			this.a = A_1;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00021365 File Offset: 0x0001F565
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00021391 File Offset: 0x0001F591
		[Localizable(true)]
		[Description("Represents the shortcut key associated with the command.")]
		public Shortcut Shortcut
		{
			get
			{
				if (!this.f() && !this.f && this.b != null)
				{
					return this.b.Shortcut;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Shortcut), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.f = true;
					this.a = value;
					this.al();
				}
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x000213CD File Offset: 0x0001F5CD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeShortcut()
		{
			return this.f;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x000213D5 File Offset: 0x0001F5D5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetShortcut()
		{
			this.Shortcut = Shortcut.None;
			this.f = false;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x000213E5 File Offset: 0x0001F5E5
		internal bool af()
		{
			if (!this.g && this.b != null)
			{
				return this.b.af();
			}
			return this.g;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00021409 File Offset: 0x0001F609
		internal void e(bool A_1)
		{
			this.g = A_1;
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00021412 File Offset: 0x0001F612
		[Browsable(false)]
		public char Mnemonic
		{
			get
			{
				if (this.a == '0' && this.b != null)
				{
					return this.b.Mnemonic;
				}
				return this.a;
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00021438 File Offset: 0x0001F638
		internal bool ag()
		{
			return this.CommandType == CommandType.Separator;
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00021444 File Offset: 0x0001F644
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00021472 File Offset: 0x0001F672
		[Description("Indicates whether the command is visible or hidded.")]
		[Localizable(false)]
		public InheritableBoolean Visible
		{
			get
			{
				if (this.f() || this.d != InheritableBoolean.Default)
				{
					return this.d;
				}
				if (this.b != null)
				{
					return this.b.Visible;
				}
				return InheritableBoolean.True;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.al();
				}
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0002148A File Offset: 0x0001F68A
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x000214B4 File Offset: 0x0001F6B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public bool IsVisible
		{
			get
			{
				if (this.d == InheritableBoolean.Default && this.b != null)
				{
					return this.b.IsVisible;
				}
				return this.d != InheritableBoolean.False;
			}
			set
			{
				if (this.IsVisible != value)
				{
					if (value)
					{
						this.Visible = InheritableBoolean.True;
						return;
					}
					this.Visible = InheritableBoolean.False;
				}
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x000214D4 File Offset: 0x0001F6D4
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x00021552 File Offset: 0x0001F752
		[Localizable(true)]
		[DefaultValue(null)]
		[Browsable(false)]
		public object ControlValue
		{
			get
			{
				switch (this.CommandType)
				{
				case CommandType.ComboBoxCommand:
				{
					UIComboBox uicomboBox = this.GetUIComboBox();
					if (uicomboBox != null)
					{
						return uicomboBox.SelectedValue;
					}
					break;
				}
				case CommandType.TextBoxCommand:
				{
					TextBox textBox = this.GetTextBox();
					if (textBox != null)
					{
						return textBox.Text;
					}
					break;
				}
				case CommandType.FontPickerCommand:
				{
					UIFontPicker uifontPicker = this.GetUIFontPicker();
					if (uifontPicker != null)
					{
						return uifontPicker.SelectedValue;
					}
					break;
				}
				case CommandType.ColorPickerCommand:
				{
					UIColorPicker uicolorPicker = this.GetUIColorPicker();
					if (uicolorPicker != null)
					{
						return uicolorPicker.SelectedColor;
					}
					break;
				}
				}
				return null;
			}
			set
			{
				this.a(this.Control, value);
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00021564 File Offset: 0x0001F764
		private void a(Control A_1, object A_2)
		{
			if (A_1 == null)
			{
				return;
			}
			if (A_1 is UIFontPicker)
			{
				UIFontPicker uifontPicker = (UIFontPicker)A_1;
				if (uifontPicker != null)
				{
					uifontPicker.SelectedValue = A_2;
					return;
				}
			}
			else if (A_1 is UIComboBox)
			{
				UIComboBox uicomboBox = (UIComboBox)A_1;
				if (uicomboBox != null)
				{
					uicomboBox.SelectedValue = A_2;
					return;
				}
			}
			else if (A_1 is TextBox)
			{
				if (!(A_2 is string) && A_2 != null)
				{
					throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓘᓏᒉᓝᓢᓙᓎᒉᒐᓜᓝᓛᓒᓗᓐᒐ"));
				}
				string text = (string)A_2;
				TextBox textBox = (TextBox)A_1;
				if (textBox != null)
				{
					textBox.Text = text;
					return;
				}
			}
			else if (A_1 is UIColorPicker)
			{
				Color selectedColor;
				if (A_2 is Color)
				{
					selectedColor = (Color)A_2;
				}
				else
				{
					if (A_2 != null)
					{
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓘᓏᒉᓝᓢᓙᓎᒉᒐᒼᓢᓜᓝᓎᓖᒗᒭᓛᓊᓠᓒᓗᓐᒗᒬᓘᓕᓘᓛᒐ"));
					}
					selectedColor = Color.Empty;
				}
				UIColorPicker uicolorPicker = (UIColorPicker)A_1;
				if (uicolorPicker != null)
				{
					uicolorPicker.SelectedColor = selectedColor;
				}
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00021638 File Offset: 0x0001F838
		internal bool ah()
		{
			if (this.m())
			{
				return false;
			}
			if (this.d == InheritableBoolean.Default)
			{
				if (this.b != null)
				{
					return this.b.ah();
				}
			}
			else if (this.d == InheritableBoolean.False)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0002166C File Offset: 0x0001F86C
		internal void f(bool A_1)
		{
			if (A_1)
			{
				this.Visible = InheritableBoolean.True;
				return;
			}
			this.Visible = InheritableBoolean.False;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00021680 File Offset: 0x0001F880
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisible()
		{
			return this.d != InheritableBoolean.Default;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0002168E File Offset: 0x0001F88E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisible()
		{
			this.Visible = InheritableBoolean.Default;
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00021697 File Offset: 0x0001F897
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x000216BB File Offset: 0x0001F8BB
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		public object Tag
		{
			get
			{
				if (this.b == null && this.b != null)
				{
					return this.b.Tag;
				}
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x000216C4 File Offset: 0x0001F8C4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTag()
		{
			return this.b != null;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000216D2 File Offset: 0x0001F8D2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTag()
		{
			this.Tag = null;
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x000216DB File Offset: 0x0001F8DB
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x000216FF File Offset: 0x0001F8FF
		[Description("A string that contains data to associate with the command.")]
		public string TagString
		{
			get
			{
				if (this.o == null && this.b != null)
				{
					return this.b.TagString;
				}
				return this.o;
			}
			set
			{
				this.o = value;
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00021708 File Offset: 0x0001F908
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTagString()
		{
			return this.o != null;
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00021716 File Offset: 0x0001F916
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTagString()
		{
			this.o = null;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0002171F File Offset: 0x0001F91F
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x00021751 File Offset: 0x0001F951
		[Localizable(true)]
		[Description("Represents the cursor that is displayed when the mouse pointer is over the command.")]
		public Cursor Cursor
		{
			get
			{
				if (!this.f() && this.a == null && this.b != null)
				{
					return this.BaseCommand.Cursor;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00021768 File Offset: 0x0001F968
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeCursor()
		{
			return this.a != null;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00021776 File Offset: 0x0001F976
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetCursor()
		{
			this.Cursor = null;
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0002177F File Offset: 0x0001F97F
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x000217AD File Offset: 0x0001F9AD
		[Localizable(false)]
		[Description("Determines whether the MDI Child Window List is appended to this item")]
		public InheritableBoolean MdiList
		{
			get
			{
				if (this.f() || this.e != InheritableBoolean.Default)
				{
					return this.e;
				}
				if (this.b != null)
				{
					return this.b.MdiList;
				}
				return InheritableBoolean.False;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					this.al();
				}
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x000217C5 File Offset: 0x0001F9C5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMdiList()
		{
			return this.e != InheritableBoolean.Default;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x000217D3 File Offset: 0x0001F9D3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMdiList()
		{
			this.MdiList = InheritableBoolean.Default;
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000217DC File Offset: 0x0001F9DC
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x00021804 File Offset: 0x0001FA04
		[Description("Represents the width of the control associated with this command.")]
		public int ControlWidth
		{
			get
			{
				if (this.n >= 0)
				{
					return this.n;
				}
				if (this.BaseCommand != null)
				{
					return this.b.ControlWidth;
				}
				return 100;
			}
			set
			{
				if (this.n != value)
				{
					this.n = value;
					if ((this.Y() || this.CommandType == CommandType.ControlPopup) && this.Control != null)
					{
						this.Control.Width = this.n;
					}
					this.al();
				}
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00021852 File Offset: 0x0001FA52
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlWidth()
		{
			return this.n != -1;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00021860 File Offset: 0x0001FA60
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlWidth()
		{
			this.ControlWidth = -1;
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00021869 File Offset: 0x0001FA69
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x00021897 File Offset: 0x0001FA97
		[Localizable(false)]
		[Description("Indicates whether the command is the default command in a menu.")]
		public InheritableBoolean DefaultItem
		{
			get
			{
				if (this.f() || this.f != InheritableBoolean.Default)
				{
					return this.f;
				}
				if (this.b != null)
				{
					return this.b.DefaultItem;
				}
				return InheritableBoolean.False;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					this.al();
				}
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x000218AF File Offset: 0x0001FAAF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDefaultItem()
		{
			return this.f != InheritableBoolean.Default;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x000218BD File Offset: 0x0001FABD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDefaultItem()
		{
			this.DefaultItem = InheritableBoolean.Default;
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x000218C6 File Offset: 0x0001FAC6
		internal bool ai()
		{
			if (this.g == InheritableBoolean.Default)
			{
				return this.b != null && this.b.ai();
			}
			return this.g != InheritableBoolean.False;
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x000218F2 File Offset: 0x0001FAF2
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x00021920 File Offset: 0x0001FB20
		[Description("Specifies wheter the text and the image of the command should be displayed on the toolbar when the command has a Control assigned")]
		[Localizable(false)]
		public InheritableBoolean ShowTextInContainers
		{
			get
			{
				if (this.f() || this.g != InheritableBoolean.Default)
				{
					return this.g;
				}
				if (this.b != null)
				{
					return this.b.ShowTextInContainers;
				}
				return InheritableBoolean.False;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					this.al();
				}
			}
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00021938 File Offset: 0x0001FB38
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeShowTextInContainers()
		{
			return this.g != InheritableBoolean.Default;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00021946 File Offset: 0x0001FB46
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetShowTextInContainers()
		{
			this.ShowTextInContainers = InheritableBoolean.Default;
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0002194F File Offset: 0x0001FB4F
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0002197D File Offset: 0x0001FB7D
		[Description("Indicates whether the UICommand is enabled.")]
		[Localizable(false)]
		public InheritableBoolean Enabled
		{
			get
			{
				if (this.f() || this.h != InheritableBoolean.Default)
				{
					return this.h;
				}
				if (this.b != null)
				{
					return this.b.Enabled;
				}
				return InheritableBoolean.True;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.al();
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00021995 File Offset: 0x0001FB95
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x000219C1 File Offset: 0x0001FBC1
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool IsEnabled
		{
			get
			{
				if (this.h == InheritableBoolean.Default)
				{
					return this.b == null || this.b.IsEnabled;
				}
				return this.h != InheritableBoolean.False;
			}
			set
			{
				if (value != this.IsEnabled)
				{
					if (value)
					{
						this.Enabled = InheritableBoolean.True;
						return;
					}
					this.Enabled = InheritableBoolean.False;
				}
			}
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x000219DE File Offset: 0x0001FBDE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeEnabled()
		{
			return this.h != InheritableBoolean.Default;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000219EC File Offset: 0x0001FBEC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetEnabled()
		{
			this.Enabled = InheritableBoolean.Default;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000219F5 File Offset: 0x0001FBF5
		internal bool aj()
		{
			if (this.e == InheritableBoolean.Default)
			{
				if (this.b != null)
				{
					return this.b.aj();
				}
			}
			else if (this.e == InheritableBoolean.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00021A1F File Offset: 0x0001FC1F
		internal void g(bool A_1)
		{
			if (A_1)
			{
				this.MdiList = InheritableBoolean.True;
				return;
			}
			this.MdiList = InheritableBoolean.False;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00021A33 File Offset: 0x0001FC33
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x00021A6D File Offset: 0x0001FC6D
		[Description("The text that is shown when the mouse hovers over this command")]
		[Localizable(true)]
		public string ToolTipText
		{
			get
			{
				if (!this.f() && this.p != null && this.p.Length <= 0 && this.b != null)
				{
					return this.b.ToolTipText;
				}
				return this.p;
			}
			set
			{
				this.p = value;
				if (this.CommandManager != null)
				{
					this.CommandManager.I();
				}
			}
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00021A89 File Offset: 0x0001FC89
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeToolTipText()
		{
			return this.p.Length > 0;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00021A99 File Offset: 0x0001FC99
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetToolTipText()
		{
			this.ToolTipText = global::a.a("");
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x00021AAB File Offset: 0x0001FCAB
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x00021AC7 File Offset: 0x0001FCC7
		[DefaultValue(FrequencyMode.Frequent)]
		[Description("Specifies whether a command is displayed as frequent or infrequent and how its click frequency is treated.")]
		[Localizable(false)]
		public FrequencyMode FrequencyMode
		{
			get
			{
				if (this.b != null)
				{
					return this.b.FrequencyMode;
				}
				return this.a;
			}
			set
			{
				if (this.b != null)
				{
					this.b.FrequencyMode = value;
					return;
				}
				this.a = value;
				this.al();
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00021AEC File Offset: 0x0001FCEC
		internal bool ak()
		{
			if (this.FrequencyMode == FrequencyMode.AlwaysFrequent)
			{
				return false;
			}
			if (this.FrequencyMode == FrequencyMode.AlwaysInfrequent)
			{
				return true;
			}
			if (this.ap() == DateTime.MinValue)
			{
				return !(this.aq() != DateTime.MinValue) && this.FrequencyMode == FrequencyMode.Infrequent;
			}
			int num = this.aa();
			if (num == 0)
			{
				return this.FrequencyMode == FrequencyMode.Infrequent;
			}
			double totalDays;
			if (this.aq() == DateTime.MinValue)
			{
				totalDays = DateTime.Now.Subtract(this.ap()).TotalDays;
				return totalDays > (double)num || this.FrequencyMode == FrequencyMode.Infrequent;
			}
			if (this.aq() > DateTime.Now)
			{
				return false;
			}
			totalDays = this.ap().Subtract(this.aq()).TotalDays;
			return totalDays > (double)num;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x00021BDF File Offset: 0x0001FDDF
		[Browsable(false)]
		public UICommandManager CommandManager
		{
			get
			{
				if (this.b != null)
				{
					return this.b.CommandManager;
				}
				return this.a;
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00021BFB File Offset: 0x0001FDFB
		internal void al()
		{
			this.a(EventArgs.Empty);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00021C08 File Offset: 0x0001FE08
		private void e(object A_1, EventArgs A_2)
		{
			this.a(EventArgs.Empty);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00021C15 File Offset: 0x0001FE15
		private void a(object A_1, CommandEventArgs A_2)
		{
			this.f(A_2);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00021C1E File Offset: 0x0001FE1E
		private void b(object A_1, CommandEventArgs A_2)
		{
			this.e(A_2);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00021C27 File Offset: 0x0001FE27
		private void c(object A_1, CommandEventArgs A_2)
		{
			this.d(A_2);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00021C30 File Offset: 0x0001FE30
		private void d(object A_1, CommandEventArgs A_2)
		{
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			this.OnControlValueChanged(commandEventArgs);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00021C4B File Offset: 0x0001FE4B
		private void e(object A_1, CommandEventArgs A_2)
		{
			this.c(A_2);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00021C54 File Offset: 0x0001FE54
		private void f(object A_1, CommandEventArgs A_2)
		{
			this.a(A_2);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00021C5D File Offset: 0x0001FE5D
		private void g(object A_1, CommandEventArgs A_2)
		{
			this.b(A_2);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00021C66 File Offset: 0x0001FE66
		private void h(object A_1, CommandEventArgs A_2)
		{
			this.h(A_2);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00021C6F File Offset: 0x0001FE6F
		private void i(object A_1, CommandEventArgs A_2)
		{
			this.g(A_2);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00021C78 File Offset: 0x0001FE78
		private void a(object A_1, CommandClosingEventArgs A_2)
		{
			this.a(A_2);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00021C81 File Offset: 0x0001FE81
		private void j(object A_1, CommandEventArgs A_2)
		{
			this.Dispose();
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00021C89 File Offset: 0x0001FE89
		private void a(object A_1, JNSCI A_2)
		{
			this.a(A_2);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00021C92 File Offset: 0x0001FE92
		private void b(object A_1, JNSCI A_2)
		{
			this.b(A_2);
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00021C9C File Offset: 0x0001FE9C
		internal void am()
		{
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			if (this.b != null)
			{
				CommandEventArgs commandEventArgs2 = new CommandEventArgs(this.BaseCommand);
				this.b.OnPopup(commandEventArgs2);
			}
			this.OnPopup(commandEventArgs);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00021CD8 File Offset: 0x0001FED8
		internal void an()
		{
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			if (this.b != null)
			{
				CommandEventArgs commandEventArgs2 = new CommandEventArgs(this.BaseCommand);
				this.b.OnCloseUp(commandEventArgs2);
			}
			this.OnCloseUp(commandEventArgs);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00021D14 File Offset: 0x0001FF14
		internal bool a(CommandCloseReason A_1)
		{
			CommandClosingEventArgs commandClosingEventArgs = new CommandClosingEventArgs(this, A_1);
			if (this.b != null)
			{
				CommandClosingEventArgs commandClosingEventArgs2 = new CommandClosingEventArgs(this.BaseCommand, A_1);
				this.b.OnClosing(commandClosingEventArgs2);
				commandClosingEventArgs.Cancel = commandClosingEventArgs2.Cancel;
			}
			this.OnClosing(commandClosingEventArgs);
			return !commandClosingEventArgs.Cancel;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00021D68 File Offset: 0x0001FF68
		internal UICommand[] ao()
		{
			if (this.CommandType == CommandType.MdiList)
			{
				Form form = this.CommandManager.z();
				if (form != null && form.MdiChildren.Length > 0)
				{
					int num = 0;
					UICommand[] array;
					if (this.Commands.Count > 0)
					{
						array = new UICommand[form.MdiChildren.Length + 1];
						array.SetValue(new UICommand
						{
							CommandType = CommandType.Separator
						}, num);
						num++;
					}
					else
					{
						array = new UICommand[form.MdiChildren.Length];
					}
					int num2 = 1;
					foreach (Form form2 in form.MdiChildren)
					{
						UICommand uicommand = new UICommand();
						uicommand.Text = string.Concat(new object[]
						{
							global::a.a("ᒏ"),
							num2,
							global::a.a("ᒉ"),
							form2.Text
						});
						if (form.ActiveMdiChild == form2)
						{
							uicommand.Checked = InheritableBoolean.True;
						}
						uicommand.Tag = form2;
						array.SetValue(uicommand, num);
						num++;
						num2++;
					}
					return array;
				}
			}
			return null;
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00021E96 File Offset: 0x00020096
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUsageData()
		{
			this.a(DateTime.MinValue);
			this.b(DateTime.MinValue);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00021EAE File Offset: 0x000200AE
		private DateTime ap()
		{
			if (this.b != null)
			{
				return this.b.a;
			}
			return this.a;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00021ECA File Offset: 0x000200CA
		private void a(DateTime A_1)
		{
			if (this.b != null)
			{
				this.b.a = A_1;
				return;
			}
			this.a = A_1;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00021EE8 File Offset: 0x000200E8
		private DateTime aq()
		{
			if (this.b != null)
			{
				return this.b.b;
			}
			return this.b;
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00021F04 File Offset: 0x00020104
		private void b(DateTime A_1)
		{
			if (this.b != null)
			{
				this.b.b = A_1;
				return;
			}
			this.b = A_1;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00021F22 File Offset: 0x00020122
		public void InvokeOnClick()
		{
			this.h = true;
			this.ar();
			this.h = false;
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00021F38 File Offset: 0x00020138
		internal void ar()
		{
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			if (this.CommandType == CommandType.ToggleButton)
			{
				if (this.IsChecked)
				{
					if (this.b != null)
					{
						this.b.Checked = InheritableBoolean.False;
						if (this.b != InheritableBoolean.Default)
						{
							this.Checked = InheritableBoolean.False;
						}
					}
					else
					{
						this.Checked = InheritableBoolean.False;
					}
				}
				else if (this.b != null)
				{
					this.b.Checked = InheritableBoolean.True;
					if (this.b != InheritableBoolean.Default)
					{
						this.Checked = InheritableBoolean.True;
					}
				}
				else
				{
					this.Checked = InheritableBoolean.True;
				}
			}
			this.b(DateTime.Now);
			this.OnClick(commandEventArgs);
			if (this.b != null)
			{
				CommandEventArgs commandEventArgs2 = new CommandEventArgs(this.BaseCommand);
				this.b.OnClick(commandEventArgs2);
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00021FEC File Offset: 0x000201EC
		internal void @as()
		{
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			if (this.b != null)
			{
				CommandEventArgs commandEventArgs2 = new CommandEventArgs(this.BaseCommand);
				this.b.OnMouseHover(commandEventArgs2);
			}
			this.OnMouseHover(commandEventArgs);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00022028 File Offset: 0x00020228
		internal void at()
		{
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			if (this.b != null)
			{
				CommandEventArgs commandEventArgs2 = new CommandEventArgs(this.BaseCommand);
				this.b.OnMouseLeave(commandEventArgs2);
			}
			this.OnMouseLeave(commandEventArgs);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00022063 File Offset: 0x00020263
		internal JNSA au()
		{
			return this.a;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0002206B File Offset: 0x0002026B
		internal void a(JNSA A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00022074 File Offset: 0x00020274
		void JNSA.OnInvalidateCommand()
		{
			this.a(EventArgs.Empty);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00022081 File Offset: 0x00020281
		ImageList JNSA.GetImageList(bool smallIcons, UICommand cmd)
		{
			if (this.a != null)
			{
				return this.a.GetImageList(smallIcons, this);
			}
			return null;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0002209A File Offset: 0x0002029A
		UICommandManager JNSA.GetCommandManager()
		{
			return this.CommandManager;
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x000220A2 File Offset: 0x000202A2
		void JNSA.OnCommandExpanded(CommandEventArgs e)
		{
			this.e(e);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x000220AB File Offset: 0x000202AB
		void JNSA.OnCommandCollapsed(CommandEventArgs e)
		{
			this.f(e);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x000220B4 File Offset: 0x000202B4
		void JNSA.OnCommandAdded(JNSCI e)
		{
			this.b(e);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000220BD File Offset: 0x000202BD
		void JNSA.OnCommandRemoved(JNSCI e)
		{
			this.a(e);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x000220C6 File Offset: 0x000202C6
		void JNSA.OnCommandControlValueChanged(CommandEventArgs e)
		{
			this.c(e);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x000220CF File Offset: 0x000202CF
		void JNSA.OnCommandClicked(CommandEventArgs e)
		{
			this.b(e.Command.aq());
			this.d(e);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000220E9 File Offset: 0x000202E9
		void JNSA.OnCommandHover(CommandEventArgs e)
		{
			this.a(e);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000220F2 File Offset: 0x000202F2
		void JNSA.OnCommandMouseLeave(CommandEventArgs e)
		{
			this.b(e);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x000220FB File Offset: 0x000202FB
		void JNSA.OnCommandPopUp(CommandEventArgs e)
		{
			this.h(e);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00022104 File Offset: 0x00020304
		void JNSA.OnCommandCloseUp(CommandEventArgs e)
		{
			this.g(e);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0002210D File Offset: 0x0002030D
		void JNSA.OnCommandClosing(CommandClosingEventArgs e)
		{
			this.a(e);
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00022116 File Offset: 0x00020316
		bool JNSA.IsInitializing
		{
			get
			{
				return this.CommandManager != null && ((JNSA)this.CommandManager).IsInitializing;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0002212D File Offset: 0x0002032D
		ISite JNSA.OwnerSite
		{
			get
			{
				if (this.Site != null)
				{
					return this.Site;
				}
				if (this.CommandManager != null)
				{
					return this.CommandManager.Site;
				}
				return this.Site;
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00022158 File Offset: 0x00020358
		void IFormatStyleOwner.PropertyChange()
		{
			this.al();
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00022160 File Offset: 0x00020360
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060006CC RID: 1740 RVA: 0x00022163 File Offset: 0x00020363
		// (remove) Token: 0x060006CD RID: 1741 RVA: 0x00022176 File Offset: 0x00020376
		[Description("Occurs when the mouse pointer hovers over the command.")]
		public event CommandEventHandler MouseHover
		{
			add
			{
				base.Events.AddHandler(UICommand.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommand.c, value);
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0002218C File Offset: 0x0002038C
		protected virtual void OnMouseHover(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.c] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060006CF RID: 1743 RVA: 0x000221BA File Offset: 0x000203BA
		// (remove) Token: 0x060006D0 RID: 1744 RVA: 0x000221CD File Offset: 0x000203CD
		[Description("Occurs when the mouse pointer leaves the command.")]
		public event CommandEventHandler MouseLeave
		{
			add
			{
				base.Events.AddHandler(UICommand.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommand.d, value);
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x000221E0 File Offset: 0x000203E0
		protected virtual void OnMouseLeave(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.d] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060006D2 RID: 1746 RVA: 0x0002220E File Offset: 0x0002040E
		// (remove) Token: 0x060006D3 RID: 1747 RVA: 0x00022221 File Offset: 0x00020421
		[Description("Occurs when the ControlValue property has changed.")]
		public event CommandEventHandler ControlValueChanged
		{
			add
			{
				base.Events.AddHandler(UICommand.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommand.e, value);
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00022234 File Offset: 0x00020434
		protected virtual void OnControlValueChanged(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.e] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060006D5 RID: 1749 RVA: 0x00022262 File Offset: 0x00020462
		// (remove) Token: 0x060006D6 RID: 1750 RVA: 0x00022275 File Offset: 0x00020475
		[Description("Occurs when the UICommand is clicked.")]
		public event CommandEventHandler Click
		{
			add
			{
				base.Events.AddHandler(UICommand.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommand.f, value);
			}
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00022288 File Offset: 0x00020488
		protected virtual void OnClick(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.f] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060006D8 RID: 1752 RVA: 0x000222B6 File Offset: 0x000204B6
		// (remove) Token: 0x060006D9 RID: 1753 RVA: 0x000222C9 File Offset: 0x000204C9
		[Description("Occurs when the drop-down window of subitems is dismissed and disappears.")]
		public event CommandEventHandler CloseUp
		{
			add
			{
				base.Events.AddHandler(UICommand.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommand.g, value);
			}
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x000222DC File Offset: 0x000204DC
		protected virtual void OnCloseUp(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.g] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060006DB RID: 1755 RVA: 0x0002230A File Offset: 0x0002050A
		// (remove) Token: 0x060006DC RID: 1756 RVA: 0x0002231D File Offset: 0x0002051D
		[Description("Occurs when the drop-down window of subitems is about to be closed.")]
		public event CommandClosingEventHandler Closing
		{
			add
			{
				base.Events.AddHandler(UICommand.h, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommand.h, value);
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00022330 File Offset: 0x00020530
		protected virtual void OnClosing(CommandClosingEventArgs e)
		{
			CommandClosingEventHandler commandClosingEventHandler = base.Events[UICommand.h] as CommandClosingEventHandler;
			if (commandClosingEventHandler != null)
			{
				commandClosingEventHandler(this, e);
			}
		}

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x060006DE RID: 1758 RVA: 0x0002235E File Offset: 0x0002055E
		// (remove) Token: 0x060006DF RID: 1759 RVA: 0x00022371 File Offset: 0x00020571
		[Description("Occurs before a list of subcommands is displayed.")]
		public event CommandEventHandler Popup
		{
			add
			{
				base.Events.AddHandler(UICommand.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(UICommand.i, value);
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00022384 File Offset: 0x00020584
		protected virtual void OnPopup(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.i] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x000223B2 File Offset: 0x000205B2
		internal void a(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.j, A_1);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x000223C5 File Offset: 0x000205C5
		internal void b(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.j, A_1);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x000223D8 File Offset: 0x000205D8
		internal void a(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.j] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00022406 File Offset: 0x00020606
		internal void c(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.k, A_1);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00022419 File Offset: 0x00020619
		internal void d(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.k, A_1);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0002242C File Offset: 0x0002062C
		internal void b(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.k] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0002245A File Offset: 0x0002065A
		internal void e(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.l, A_1);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0002246D File Offset: 0x0002066D
		internal void f(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.l, A_1);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00022480 File Offset: 0x00020680
		internal void c(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.l] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x000224AE File Offset: 0x000206AE
		internal void g(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.m, A_1);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x000224C1 File Offset: 0x000206C1
		internal void h(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.m, A_1);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x000224D4 File Offset: 0x000206D4
		internal void d(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.m] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00022502 File Offset: 0x00020702
		internal void i(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.n, A_1);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00022515 File Offset: 0x00020715
		internal void j(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.n, A_1);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00022528 File Offset: 0x00020728
		internal void e(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.n] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00022556 File Offset: 0x00020756
		internal void k(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.o, A_1);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00022569 File Offset: 0x00020769
		internal void l(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.o, A_1);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0002257C File Offset: 0x0002077C
		internal void f(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.o] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x000225AA File Offset: 0x000207AA
		internal void m(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.p, A_1);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x000225BD File Offset: 0x000207BD
		internal void n(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.p, A_1);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x000225D0 File Offset: 0x000207D0
		internal void g(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.p] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x000225FE File Offset: 0x000207FE
		internal void a(CommandClosingEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.q, A_1);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00022611 File Offset: 0x00020811
		internal void b(CommandClosingEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.q, A_1);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00022624 File Offset: 0x00020824
		internal void a(CommandClosingEventArgs A_1)
		{
			CommandClosingEventHandler commandClosingEventHandler = base.Events[UICommand.q] as CommandClosingEventHandler;
			if (commandClosingEventHandler != null)
			{
				commandClosingEventHandler(this, A_1);
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00022652 File Offset: 0x00020852
		internal void o(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.r, A_1);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00022665 File Offset: 0x00020865
		internal void p(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.r, A_1);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00022678 File Offset: 0x00020878
		internal void h(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.r] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000226A6 File Offset: 0x000208A6
		internal void a(JNSCJ A_1)
		{
			base.Events.AddHandler(UICommand.s, A_1);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x000226B9 File Offset: 0x000208B9
		internal void b(JNSCJ A_1)
		{
			base.Events.RemoveHandler(UICommand.s, A_1);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x000226CC File Offset: 0x000208CC
		internal void a(JNSCI A_1)
		{
			JNSCJ jnscj = base.Events[UICommand.s] as JNSCJ;
			if (jnscj != null)
			{
				jnscj(this, A_1);
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000226FA File Offset: 0x000208FA
		internal void c(JNSCJ A_1)
		{
			base.Events.AddHandler(UICommand.t, A_1);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0002270D File Offset: 0x0002090D
		internal void d(JNSCJ A_1)
		{
			base.Events.RemoveHandler(UICommand.t, A_1);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00022720 File Offset: 0x00020920
		internal void b(JNSCI A_1)
		{
			JNSCJ jnscj = base.Events[UICommand.t] as JNSCJ;
			if (jnscj != null)
			{
				jnscj(this, A_1);
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0002274E File Offset: 0x0002094E
		internal void q(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.u, A_1);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00022761 File Offset: 0x00020961
		internal void r(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.u, A_1);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00022774 File Offset: 0x00020974
		private void i(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.u] as CommandEventHandler;
			if (commandEventHandler != null && !this.l())
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x000227AA File Offset: 0x000209AA
		internal void a(EventHandler A_1)
		{
			base.Events.AddHandler(UICommand.v, A_1);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x000227BD File Offset: 0x000209BD
		internal void b(EventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.v, A_1);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x000227D0 File Offset: 0x000209D0
		internal void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[UICommand.v] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x000227FE File Offset: 0x000209FE
		internal void s(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.w, A_1);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00022811 File Offset: 0x00020A11
		internal void t(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.w, A_1);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00022824 File Offset: 0x00020A24
		internal void j(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.w] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00022852 File Offset: 0x00020A52
		internal void u(CommandEventHandler A_1)
		{
			base.Events.AddHandler(UICommand.x, A_1);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00022865 File Offset: 0x00020A65
		internal void v(CommandEventHandler A_1)
		{
			base.Events.RemoveHandler(UICommand.x, A_1);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00022878 File Offset: 0x00020A78
		internal void k(CommandEventArgs A_1)
		{
			CommandEventHandler commandEventHandler = base.Events[UICommand.x] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, A_1);
			}
		}

		// Token: 0x0400015A RID: 346
		private string a = global::a.a("");

		// Token: 0x0400015B RID: 347
		private bool a = true;

		// Token: 0x0400015C RID: 348
		private int a = -1;

		// Token: 0x0400015D RID: 349
		private int b = -1;

		// Token: 0x0400015E RID: 350
		private UICommand a;

		// Token: 0x0400015F RID: 351
		private UICommand b;

		// Token: 0x04000160 RID: 352
		private bool b;

		// Token: 0x04000161 RID: 353
		internal bool c;

		// Token: 0x04000162 RID: 354
		internal Guid a;

		// Token: 0x04000163 RID: 355
		private bool d;

		// Token: 0x04000164 RID: 356
		private string b = global::a.a("");

		// Token: 0x04000165 RID: 357
		private CommandAlignment a;

		// Token: 0x04000166 RID: 358
		private ContentAlignment a;

		// Token: 0x04000167 RID: 359
		private ContentAlignment b;

		// Token: 0x04000168 RID: 360
		private TextImageRelation a;

		// Token: 0x04000169 RID: 361
		private Size a;

		// Token: 0x0400016A RID: 362
		private InheritableBoolean a;

		// Token: 0x0400016B RID: 363
		internal CommandMergeType a;

		// Token: 0x0400016C RID: 364
		private int c = -1;

		// Token: 0x0400016D RID: 365
		private int d;

		// Token: 0x0400016E RID: 366
		private string c = global::a.a("");

		// Token: 0x0400016F RID: 367
		private UICommandCategory a;

		// Token: 0x04000170 RID: 368
		private InheritableBoolean b;

		// Token: 0x04000171 RID: 369
		private InheritableBoolean c;

		// Token: 0x04000172 RID: 370
		private Control a;

		// Token: 0x04000173 RID: 371
		private CommandStyle a;

		// Token: 0x04000174 RID: 372
		internal bool e = true;

		// Token: 0x04000175 RID: 373
		private CommandType a = CommandType.Command;

		// Token: 0x04000176 RID: 374
		private Hashtable a;

		// Token: 0x04000177 RID: 375
		private string d = global::a.a("");

		// Token: 0x04000178 RID: 376
		private Icon a;

		// Token: 0x04000179 RID: 377
		private int e = -1;

		// Token: 0x0400017A RID: 378
		private string e = global::a.a("");

		// Token: 0x0400017B RID: 379
		private int f = -1;

		// Token: 0x0400017C RID: 380
		private string f = global::a.a("");

		// Token: 0x0400017D RID: 381
		private int g = -1;

		// Token: 0x0400017E RID: 382
		private string g = global::a.a("");

		// Token: 0x0400017F RID: 383
		private int h = -1;

		// Token: 0x04000180 RID: 384
		private string h = global::a.a("");

		// Token: 0x04000181 RID: 385
		private int i = -1;

		// Token: 0x04000182 RID: 386
		private string i = global::a.a("");

		// Token: 0x04000183 RID: 387
		private int j = -1;

		// Token: 0x04000184 RID: 388
		private string j = global::a.a("");

		// Token: 0x04000185 RID: 389
		private int k = -1;

		// Token: 0x04000186 RID: 390
		private string k = global::a.a("");

		// Token: 0x04000187 RID: 391
		private int l = -1;

		// Token: 0x04000188 RID: 392
		private string l = global::a.a("");

		// Token: 0x04000189 RID: 393
		private int m = -1;

		// Token: 0x0400018A RID: 394
		private Color a = Color.Empty;

		// Token: 0x0400018B RID: 395
		private Image a;

		// Token: 0x0400018C RID: 396
		private string m = global::a.a("");

		// Token: 0x0400018D RID: 397
		private string n = global::a.a("");

		// Token: 0x0400018E RID: 398
		private UIStateStyles a;

		// Token: 0x0400018F RID: 399
		private UIPopupSettings a;

		// Token: 0x04000190 RID: 400
		private UICommandCollection a;

		// Token: 0x04000191 RID: 401
		private object a;

		// Token: 0x04000192 RID: 402
		private bool f;

		// Token: 0x04000193 RID: 403
		private Shortcut a;

		// Token: 0x04000194 RID: 404
		private bool g;

		// Token: 0x04000195 RID: 405
		private char a = '0';

		// Token: 0x04000196 RID: 406
		internal InheritableBoolean d;

		// Token: 0x04000197 RID: 407
		private object b;

		// Token: 0x04000198 RID: 408
		private string o;

		// Token: 0x04000199 RID: 409
		private Cursor a;

		// Token: 0x0400019A RID: 410
		private InheritableBoolean e;

		// Token: 0x0400019B RID: 411
		private int n = -1;

		// Token: 0x0400019C RID: 412
		private InheritableBoolean f;

		// Token: 0x0400019D RID: 413
		private InheritableBoolean g;

		// Token: 0x0400019E RID: 414
		private InheritableBoolean h;

		// Token: 0x0400019F RID: 415
		private string p = global::a.a("");

		// Token: 0x040001A0 RID: 416
		private FrequencyMode a = FrequencyMode.Frequent;

		// Token: 0x040001A1 RID: 417
		internal UICommandManager a;

		// Token: 0x040001A2 RID: 418
		private DateTime a = DateTime.MinValue;

		// Token: 0x040001A3 RID: 419
		private DateTime b = DateTime.MinValue;

		// Token: 0x040001A4 RID: 420
		internal bool h;

		// Token: 0x040001A5 RID: 421
		private JNSA a;

		// Token: 0x040001A6 RID: 422
		private static readonly object c = new object();

		// Token: 0x040001A7 RID: 423
		private static readonly object d = new object();

		// Token: 0x040001A8 RID: 424
		private static readonly object e = new object();

		// Token: 0x040001A9 RID: 425
		private static readonly object f = new object();

		// Token: 0x040001AA RID: 426
		private static readonly object g = new object();

		// Token: 0x040001AB RID: 427
		private static readonly object h = new object();

		// Token: 0x040001AC RID: 428
		private static readonly object i = new object();

		// Token: 0x040001AD RID: 429
		private static readonly object j = new object();

		// Token: 0x040001AE RID: 430
		private static readonly object k = new object();

		// Token: 0x040001AF RID: 431
		private static readonly object l = new object();

		// Token: 0x040001B0 RID: 432
		private static readonly object m = new object();

		// Token: 0x040001B1 RID: 433
		private static readonly object n = new object();

		// Token: 0x040001B2 RID: 434
		private static readonly object o = new object();

		// Token: 0x040001B3 RID: 435
		private static readonly object p = new object();

		// Token: 0x040001B4 RID: 436
		private static readonly object q = new object();

		// Token: 0x040001B5 RID: 437
		private static readonly object r = new object();

		// Token: 0x040001B6 RID: 438
		private static readonly object s = new object();

		// Token: 0x040001B7 RID: 439
		private static readonly object t = new object();

		// Token: 0x040001B8 RID: 440
		private static readonly object u = new object();

		// Token: 0x040001B9 RID: 441
		private static readonly object v = new object();

		// Token: 0x040001BA RID: 442
		private static readonly object w = new object();

		// Token: 0x040001BB RID: 443
		private static readonly object x = new object();
	}
}
