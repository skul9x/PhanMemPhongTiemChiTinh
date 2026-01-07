using System;
using System.CodeDom;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200015C RID: 348
	public class EditContextMenuSerializer : CodeDomSerializer
	{
		// Token: 0x06001D6A RID: 7530 RVA: 0x000B8A6C File Offset: 0x000B6C6C
		public override object Deserialize(IDesignerSerializationManager manager, object codeObject)
		{
			CodeDomSerializer codeDomSerializer = (CodeDomSerializer)manager.GetSerializer(typeof(UIEditContextMenu).BaseType, typeof(CodeDomSerializer));
			return codeDomSerializer.Deserialize(manager, codeObject);
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x000B8AA8 File Offset: 0x000B6CA8
		private CodeDomSerializer a(Type A_1)
		{
			Type type = A_1.Assembly.GetType(base.GetType().FullName, true, true);
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			return (CodeDomSerializer)constructor.Invoke(null);
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x000B8AE8 File Offset: 0x000B6CE8
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			object obj = null;
			try
			{
				if (value.GetType() != typeof(UIEditContextMenu) && string.Compare(value.GetType().FullName, typeof(UIEditContextMenu).FullName, true, CultureInfo.InvariantCulture) == 0)
				{
					CodeDomSerializer codeDomSerializer = this.a(value.GetType());
					return codeDomSerializer.Serialize(manager, value);
				}
				CodeDomSerializer codeDomSerializer2 = (CodeDomSerializer)manager.GetSerializer(value.GetType().BaseType, typeof(CodeDomSerializer));
				obj = codeDomSerializer2.Serialize(manager, value);
				CodeStatementCollection codeStatementCollection = null;
				if (obj is CodeStatementCollection)
				{
					codeStatementCollection = (CodeStatementCollection)obj;
					for (int i = codeStatementCollection.Count - 1; i >= 0; i--)
					{
						if (codeStatementCollection[i] is CodeExpressionStatement)
						{
							CodeExpressionStatement codeExpressionStatement = (CodeExpressionStatement)codeStatementCollection[i];
							if (codeExpressionStatement.Expression is CodeMethodInvokeExpression)
							{
								CodeMethodInvokeExpression codeMethodInvokeExpression = (CodeMethodInvokeExpression)codeExpressionStatement.Expression;
								if (codeMethodInvokeExpression.Method.TargetObject is CodeCastExpression)
								{
									CodeCastExpression codeCastExpression = (CodeCastExpression)codeMethodInvokeExpression.Method.TargetObject;
									if (string.Compare(codeCastExpression.TargetType.BaseType, typeof(ISupportInitialize).FullName, true) == 0)
									{
										codeStatementCollection.RemoveAt(i);
									}
								}
							}
						}
					}
				}
				UIEditContextMenu uieditContextMenu = (UIEditContextMenu)value;
				if (uieditContextMenu.a != null && uieditContextMenu.a.Count > 0)
				{
					foreach (object obj2 in uieditContextMenu.a)
					{
						Control value2 = (Control)obj2;
						CodeFieldReferenceExpression targetObject = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), manager.GetName(uieditContextMenu.a()));
						CodePropertyReferenceExpression targetObject2 = new CodePropertyReferenceExpression(targetObject, global::a.a("ᒮᓍᓒᓝᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞ"));
						CodeFieldReferenceExpression codeFieldReferenceExpression = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), manager.GetName(value2));
						CodePrimitiveExpression codePrimitiveExpression = new CodePrimitiveExpression(true);
						CodeExpression value3 = new CodeMethodInvokeExpression(targetObject2, global::a.a("ᒼᓎᓝᒾᓜᓎᒳᓊᓗᓞᓜᒮᓍᓒᓝᒶᓎᓗᓞ"), new CodeExpression[]
						{
							codeFieldReferenceExpression,
							codePrimitiveExpression
						});
						codeStatementCollection.Add(value3);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), global::a.a("ᒮᓍᓒᓝᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᒼᓎᓛᓒᓊᓕᓒᓣᓎᓛᒗᒼᓎᓛᓒᓊᓕᓒᓣᓎ"));
			}
			return obj;
		}
	}
}
