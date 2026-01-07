using System;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000064 RID: 100
	public class ButtonBarGroupSerializer : CodeDomSerializer
	{
		// Token: 0x0600051A RID: 1306 RVA: 0x00023880 File Offset: 0x00021A80
		private CodeDomSerializer a(Type A_1)
		{
			Type type = A_1.Assembly.GetType(base.GetType().FullName, true, true);
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			return (CodeDomSerializer)constructor.Invoke(null);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x000238C0 File Offset: 0x00021AC0
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			object result = null;
			try
			{
				if (value.GetType() != typeof(ButtonBarGroup) && string.Compare(value.GetType().FullName, typeof(ButtonBarGroup).FullName, true, CultureInfo.InvariantCulture) == 0)
				{
					CodeDomSerializer codeDomSerializer = this.a(value.GetType());
					return codeDomSerializer.Serialize(manager, value);
				}
				ButtonBarGroup buttonBarGroup = value as ButtonBarGroup;
				if (buttonBarGroup != null)
				{
					string text = this.a(buttonBarGroup);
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
				MessageBox.Show(ex.ToString(), global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒰᓛᓘᓞᓙᒼᓎᓛᓒᓊᓕᓒᓣᓎᓛᒗᒼᓎᓛᓒᓊᓕᓒᓣᓎ"));
			}
			return result;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000239A0 File Offset: 0x00021BA0
		private string a(ButtonBarGroup A_1)
		{
			Control buttonBar = A_1.ButtonBar;
			string text = global::a.a("");
			if (buttonBar != null)
			{
				try
				{
					return buttonBar.Name + global::a.a("ᓈᒰᓛᓘᓞᓙᓈ") + A_1.Index;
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
