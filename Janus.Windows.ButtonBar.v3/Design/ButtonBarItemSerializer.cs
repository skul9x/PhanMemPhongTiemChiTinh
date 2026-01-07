using System;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000009 RID: 9
	public class ButtonBarItemSerializer : CodeDomSerializer
	{
		// Token: 0x060001CD RID: 461 RVA: 0x0001195C File Offset: 0x0000FB5C
		private CodeDomSerializer a(Type A_1)
		{
			Type type = A_1.Assembly.GetType(base.GetType().FullName, true, true);
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			return (CodeDomSerializer)constructor.Invoke(null);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001199C File Offset: 0x0000FB9C
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			object result = null;
			try
			{
				if (value.GetType() != typeof(ButtonBarItem) && string.Compare(value.GetType().FullName, typeof(ButtonBarItem).FullName, true, CultureInfo.InvariantCulture) == 0)
				{
					CodeDomSerializer codeDomSerializer = this.a(value.GetType());
					return codeDomSerializer.Serialize(manager, value);
				}
				ButtonBarItem buttonBarItem = value as ButtonBarItem;
				if (buttonBarItem != null)
				{
					string text = this.a(buttonBarItem);
					if (text != null)
					{
						manager.SetName(value, text);
					}
				}
				CodeDomSerializer codeDomSerializer2 = (CodeDomSerializer)manager.GetSerializer(value.GetType().BaseType, typeof(CodeDomSerializer));
				result = codeDomSerializer2.Serialize(manager, value);
				return result;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒲᓝᓎᓖᒼᓎᓛᓒᓊᓕᓒᓣᓎᓛᒗᒼᓎᓛᓒᓊᓕᓒᓣᓎ"));
			}
			return result;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00011A7C File Offset: 0x0000FC7C
		private string a(ButtonBarItem A_1)
		{
			Control buttonBar = A_1.ButtonBar;
			string text = global::a.a("");
			if (buttonBar != null)
			{
				try
				{
					return string.Concat(new object[]
					{
						buttonBar.Name,
						global::a.a("ᓈᒲᓝᓎᓖᓈ"),
						A_1.Group.Index,
						global::a.a("ᓈ"),
						A_1.b
					});
				}
				catch
				{
					return null;
				}
			}
			return null;
		}
	}
}
