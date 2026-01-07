using System;
using System.CodeDom;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000EF RID: 239
	public class UICommandSerializer : CodeDomSerializer
	{
		// Token: 0x060019C2 RID: 6594 RVA: 0x000A5384 File Offset: 0x000A3584
		public override object Deserialize(IDesignerSerializationManager manager, object codeObject)
		{
			object result;
			try
			{
				CodeDomSerializer codeDomSerializer = (CodeDomSerializer)manager.GetSerializer(typeof(UICommand).BaseType, typeof(CodeDomSerializer));
				if (codeObject is CodeStatementCollection)
				{
					CodeStatementCollection codeStatementCollection = (CodeStatementCollection)codeObject;
					foreach (object obj in codeStatementCollection)
					{
						CodeStatement codeStatement = (CodeStatement)obj;
						if (codeStatement is CodeExpressionStatement)
						{
							CodeExpressionStatement codeExpressionStatement = (CodeExpressionStatement)codeStatement;
							if (codeExpressionStatement.Expression is CodeMethodInvokeExpression)
							{
								CodeMethodInvokeExpression codeMethodInvokeExpression = (CodeMethodInvokeExpression)codeExpressionStatement.Expression;
								if (string.Compare(codeMethodInvokeExpression.Method.MethodName, global::a.a("ᒪᓍᓍᒻᓊᓗᓐᓎ"), true) == 0)
								{
									string[] array = this.a(codeMethodInvokeExpression);
									foreach (string name in array)
									{
										manager.GetInstance(name);
									}
								}
								else if (string.Compare(codeMethodInvokeExpression.Method.MethodName, global::a.a("ᒪᓍᓍ"), true) == 0 && codeMethodInvokeExpression.Parameters[0] is CodeVariableReferenceExpression)
								{
									CodeVariableReferenceExpression codeVariableReferenceExpression = (CodeVariableReferenceExpression)codeMethodInvokeExpression.Parameters[0];
									manager.GetInstance(codeVariableReferenceExpression.VariableName);
								}
							}
						}
					}
				}
				object obj2 = codeDomSerializer.Deserialize(manager, codeObject);
				result = obj2;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
				result = null;
			}
			return result;
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x000A5534 File Offset: 0x000A3734
		private string[] a(CodeMethodInvokeExpression A_1)
		{
			ArrayList arrayList = new ArrayList();
			if (A_1.Parameters[0] is CodeArrayCreateExpression)
			{
				CodeArrayCreateExpression codeArrayCreateExpression = (CodeArrayCreateExpression)A_1.Parameters[0];
				foreach (object obj in codeArrayCreateExpression.Initializers)
				{
					CodeExpression codeExpression = (CodeExpression)obj;
					if (codeExpression is CodeVariableReferenceExpression)
					{
						CodeVariableReferenceExpression codeVariableReferenceExpression = (CodeVariableReferenceExpression)codeExpression;
						arrayList.Add(codeVariableReferenceExpression.VariableName);
					}
				}
			}
			string[] array = new string[arrayList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (string)arrayList[i];
			}
			return array;
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x000A5608 File Offset: 0x000A3808
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			CodeDomSerializer codeDomSerializer = (CodeDomSerializer)manager.GetSerializer(typeof(Component), typeof(CodeDomSerializer));
			return codeDomSerializer.Serialize(manager, value);
		}
	}
}
