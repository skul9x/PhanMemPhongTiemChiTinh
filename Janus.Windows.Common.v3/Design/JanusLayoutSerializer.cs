using System;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000023 RID: 35
	public abstract class JanusLayoutSerializer : CodeDomSerializer
	{
		// Token: 0x06000238 RID: 568 RVA: 0x0001A65D File Offset: 0x0001965D
		public JanusLayoutSerializer()
		{
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000239 RID: 569
		protected abstract Type LayoutType { get; }

		// Token: 0x0600023A RID: 570 RVA: 0x0001A668 File Offset: 0x00019668
		private CodeDomSerializer a(Type A_1)
		{
			Type type = A_1.Assembly.GetType(base.GetType().FullName, true, true);
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			return (CodeDomSerializer)constructor.Invoke(null);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0001A6A8 File Offset: 0x000196A8
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			object result = null;
			try
			{
				Type type = value.GetType();
				while (type != null && string.Compare(type.FullName, this.LayoutType.FullName, true, CultureInfo.InvariantCulture) != 0)
				{
					type = type.BaseType;
				}
				if (type != this.LayoutType && string.Compare(type.FullName, this.LayoutType.FullName, true, CultureInfo.InvariantCulture) == 0)
				{
					CodeDomSerializer codeDomSerializer = this.a(type);
					return codeDomSerializer.Serialize(manager, value);
				}
				IJanusLayout janusLayout = value as IJanusLayout;
				if (janusLayout != null)
				{
					janusLayout.Update();
					string text = this.a(janusLayout);
					if (text != null)
					{
						manager.SetName(value, text);
						for (int i = 0; i < janusLayout.LayoutReferences.Count; i++)
						{
							JanusLayoutReference instance = janusLayout.LayoutReferences[i];
							manager.SetName(instance, text + global::a.a("ᓈᒻᓎᓏᓎᓛᓎᓗᓌᓎᓈ") + i);
						}
					}
				}
				CodeDomSerializer codeDomSerializer2 = (CodeDomSerializer)manager.GetSerializer(type.BaseType, typeof(CodeDomSerializer));
				result = codeDomSerializer2.Serialize(manager, value);
				return result;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), global::a.a("ᒵᓊᓢᓘᓞᓝᒼᓎᓛᓒᓊᓕᓒᓣᓎᓛᒗᒼᓎᓛᓒᓊᓕᓒᓣᓎ"));
			}
			return result;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0001A7FC File Offset: 0x000197FC
		private string a(IJanusLayout A_1)
		{
			Control control = A_1.Owner as Control;
			if (control != null)
			{
				return control.Name + global::a.a("ᓈ") + A_1.DesignTimeName;
			}
			IJanusLayout janusLayout = A_1.Owner as IJanusLayout;
			if (janusLayout != null)
			{
				return this.a(janusLayout) + global::a.a("ᓈ") + A_1.DesignTimeName;
			}
			return null;
		}
	}
}
