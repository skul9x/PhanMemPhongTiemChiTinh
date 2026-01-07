using System;
using System.CodeDom;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000002 RID: 2
	public class PanelManagerSerializer : CodeDomSerializer
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002334 File Offset: 0x00000534
		private object a(object A_1, string A_2, object[] A_3)
		{
			try
			{
				MethodInfo method = A_1.GetType().GetMethod(A_2, BindingFlags.NonPublic);
				return method.Invoke(A_1, A_3);
			}
			catch
			{
				MessageBox.Show(global::a.a("ᒮᓛᓛᓘᓛᒉᓝᓛᓢᓒᓗᓐᒉᓝᓘᒉᓒᓗᓟᓘᓔᓎᒉᓖᓎᓝᓑᓘᓍᒉᒐ") + A_2 + global::a.a("ᒐ"));
			}
			return null;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002394 File Offset: 0x00000594
		public override string GetTargetComponentName(CodeStatement statement, CodeExpression expression, Type targetType)
		{
			return base.GetTargetComponentName(statement, expression, targetType);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000023A0 File Offset: 0x000005A0
		public override object Deserialize(IDesignerSerializationManager manager, object codeObject)
		{
			CodeDomSerializer codeDomSerializer = (CodeDomSerializer)manager.GetSerializer(typeof(UIPanelManager).BaseType, typeof(CodeDomSerializer));
			object obj = codeDomSerializer.Deserialize(manager, codeObject);
			this.a = (obj as UIPanelManager);
			manager.SerializationComplete += this.a;
			return obj;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000023FC File Offset: 0x000005FC
		private void a(object A_1, EventArgs A_2)
		{
			IDesignerSerializationManager designerSerializationManager = A_1 as IDesignerSerializationManager;
			if (this.a == null && designerSerializationManager != null)
			{
				IDesignerHost designerHost = designerSerializationManager.GetService(typeof(IDesignerHost)) as IDesignerHost;
				if (designerHost != null)
				{
					foreach (object obj in designerHost.Container.Components)
					{
						IComponent component = (IComponent)obj;
						if (component is UIPanelManager)
						{
							this.a = (component as UIPanelManager);
							break;
						}
					}
				}
			}
			if (this.a != null && this.a.T() != null)
			{
				this.a.T().b(true);
				this.a.N();
			}
			if (designerSerializationManager != null)
			{
				designerSerializationManager.SerializationComplete -= this.a;
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000024E0 File Offset: 0x000006E0
		private CodeDomSerializer a(Type A_1)
		{
			Type type = A_1.Assembly.GetType(base.GetType().FullName, true, true);
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			return (CodeDomSerializer)constructor.Invoke(null);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002520 File Offset: 0x00000720
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			object obj = null;
			try
			{
				Type type = value.GetType();
				while (type != null && string.Compare(type.FullName, typeof(UIPanelManager).FullName, true, CultureInfo.InvariantCulture) != 0)
				{
					type = type.BaseType;
				}
				if (type != typeof(UIPanelManager) && string.Compare(type.FullName, typeof(UIPanelManager).FullName, true, CultureInfo.InvariantCulture) == 0)
				{
					CodeDomSerializer codeDomSerializer = this.a(type);
					return codeDomSerializer.Serialize(manager, value);
				}
				CodeDomSerializer codeDomSerializer2 = (CodeDomSerializer)manager.GetSerializer(type.BaseType, typeof(CodeDomSerializer));
				obj = codeDomSerializer2.Serialize(manager, value);
				CodeStatementCollection codeStatementCollection = null;
				if (obj is CodeStatementCollection)
				{
					codeStatementCollection = (CodeStatementCollection)obj;
				}
				UIPanelManager uipanelManager = (UIPanelManager)value;
				if (uipanelManager.Panels.Count > 0)
				{
					this.a(uipanelManager, uipanelManager.Panels, codeStatementCollection);
					codeStatementCollection.Add(new CodeCommentStatement(global::a.a("")));
					codeStatementCollection.Add(new CodeCommentStatement(global::a.a("ᒭᓎᓜᓒᓐᓗᒉᒽᓒᓖᓎᒉᒹᓊᓗᓎᓕᒉᒲᓗᓏᓘᒣ")));
					codeStatementCollection.Add(new CodeCommentStatement(global::a.a("")));
					CodeFieldReferenceExpression codeFieldReferenceExpression = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), manager.GetName(value));
					CodeExpression value2 = new CodeMethodInvokeExpression(codeFieldReferenceExpression, global::a.a("ᒫᓎᓐᓒᓗᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[0]);
					codeStatementCollection.Add(value2);
					JNSDK jnsdk = uipanelManager.Z();
					jnsdk.a().b();
					this.a(jnsdk.a().a(), codeStatementCollection, codeFieldReferenceExpression);
					jnsdk.b().b();
					this.b(jnsdk.b().a(), codeStatementCollection, codeFieldReferenceExpression);
					value2 = new CodeMethodInvokeExpression(codeFieldReferenceExpression, global::a.a("ᒮᓗᓍᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[0]);
					codeStatementCollection.Add(value2);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), global::a.a("ᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒼᓎᓛᓒᓊᓕᓒᓣᓎᓛᒗᒼᓎᓛᓒᓊᓕᓒᓣᓎ"));
			}
			return obj;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002738 File Offset: 0x00000938
		private void a(JNSDM A_1, CodeStatementCollection A_2, CodeFieldReferenceExpression A_3)
		{
			foreach (object obj in ((IEnumerable)A_1))
			{
				JNSDL jnsdl = (JNSDL)obj;
				CodeExpression codeExpression = new CodeObjectCreateExpression(typeof(Guid), new CodeExpression[]
				{
					new CodePrimitiveExpression(jnsdl.a().ToString())
				});
				CodeExpression codeExpression2 = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(typeof(PanelDockStyle)), jnsdl.a().ToString());
				CodeExpression codeExpression3 = new CodeObjectCreateExpression(typeof(Size), new CodeExpression[]
				{
					new CodePrimitiveExpression(jnsdl.a().Width),
					new CodePrimitiveExpression(jnsdl.a().Height)
				});
				CodeExpression codeExpression4 = new CodePrimitiveExpression(jnsdl.b());
				if (jnsdl.c())
				{
					CodeExpression codeExpression5 = new CodePrimitiveExpression(jnsdl.a());
					CodeExpression codeExpression6 = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(typeof(PanelGroupStyle)), jnsdl.a().ToString());
					CodeExpression value = new CodeMethodInvokeExpression(A_3, global::a.a("ᒪᓍᓍᒭᓘᓌᓔᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[]
					{
						codeExpression,
						codeExpression6,
						codeExpression2,
						codeExpression5,
						codeExpression3,
						codeExpression4
					});
					A_2.Add(value);
					this.c(jnsdl.a(), A_2, A_3);
				}
				else
				{
					CodeExpression value = new CodeMethodInvokeExpression(A_3, global::a.a("ᒪᓍᓍᒭᓘᓌᓔᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[]
					{
						codeExpression,
						codeExpression2,
						codeExpression3,
						codeExpression4
					});
					A_2.Add(value);
				}
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002934 File Offset: 0x00000B34
		private void b(JNSDM A_1, CodeStatementCollection A_2, CodeFieldReferenceExpression A_3)
		{
			foreach (object obj in ((IEnumerable)A_1))
			{
				JNSDL jnsdl = (JNSDL)obj;
				CodeExpression codeExpression = new CodeObjectCreateExpression(typeof(Guid), new CodeExpression[]
				{
					new CodePrimitiveExpression(jnsdl.a().ToString())
				});
				CodeExpression codeExpression2 = new CodeObjectCreateExpression(typeof(Size), new CodeExpression[]
				{
					new CodePrimitiveExpression(jnsdl.a().Width),
					new CodePrimitiveExpression(jnsdl.a().Height)
				});
				CodeExpression codeExpression3 = new CodeObjectCreateExpression(typeof(Point), new CodeExpression[]
				{
					new CodePrimitiveExpression(jnsdl.a().X),
					new CodePrimitiveExpression(jnsdl.a().Y)
				});
				CodeExpression codeExpression4 = new CodePrimitiveExpression(jnsdl.b());
				if (jnsdl.c())
				{
					CodeExpression codeExpression5 = new CodePrimitiveExpression(jnsdl.a());
					CodeExpression codeExpression6 = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(typeof(PanelGroupStyle)), jnsdl.a().ToString());
					CodeExpression value = new CodeMethodInvokeExpression(A_3, global::a.a("ᒪᓍᓍᒯᓕᓘᓊᓝᓒᓗᓐᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[]
					{
						codeExpression,
						codeExpression6,
						codeExpression5,
						codeExpression3,
						codeExpression2,
						codeExpression4
					});
					A_2.Add(value);
					this.d(jnsdl.a(), A_2, A_3);
				}
				else
				{
					CodeExpression value = new CodeMethodInvokeExpression(A_3, global::a.a("ᒪᓍᓍᒯᓕᓘᓊᓝᓒᓗᓐᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[]
					{
						codeExpression,
						codeExpression3,
						codeExpression2,
						codeExpression4
					});
					A_2.Add(value);
				}
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002B60 File Offset: 0x00000D60
		private void c(JNSDM A_1, CodeStatementCollection A_2, CodeFieldReferenceExpression A_3)
		{
			foreach (object obj in ((IEnumerable)A_1))
			{
				JNSDL jnsdl = (JNSDL)obj;
				CodeExpression codeExpression = new CodeObjectCreateExpression(typeof(Guid), new CodeExpression[]
				{
					new CodePrimitiveExpression(jnsdl.a().ToString())
				});
				CodeExpression codeExpression2 = new CodeObjectCreateExpression(typeof(Guid), new CodeExpression[]
				{
					new CodePrimitiveExpression(jnsdl.b().a().ToString())
				});
				CodeExpression codeExpression3 = new CodePrimitiveExpression(jnsdl.a());
				CodeExpression codeExpression4 = new CodePrimitiveExpression(jnsdl.b());
				if (jnsdl.c())
				{
					CodeExpression codeExpression5 = new CodePrimitiveExpression(jnsdl.a());
					CodeExpression codeExpression6 = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(typeof(PanelGroupStyle)), jnsdl.a().ToString());
					CodeExpression value = new CodeMethodInvokeExpression(A_3, global::a.a("ᒪᓍᓍᒭᓘᓌᓔᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[]
					{
						codeExpression,
						codeExpression2,
						codeExpression6,
						codeExpression5,
						codeExpression3,
						codeExpression4
					});
					A_2.Add(value);
					this.c(jnsdl.a(), A_2, A_3);
				}
				else
				{
					CodeExpression value = new CodeMethodInvokeExpression(A_3, global::a.a("ᒪᓍᓍᒭᓘᓌᓔᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[]
					{
						codeExpression,
						codeExpression2,
						codeExpression3,
						codeExpression4
					});
					A_2.Add(value);
				}
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002D30 File Offset: 0x00000F30
		private void d(JNSDM A_1, CodeStatementCollection A_2, CodeFieldReferenceExpression A_3)
		{
			foreach (object obj in ((IEnumerable)A_1))
			{
				JNSDL jnsdl = (JNSDL)obj;
				CodeExpression codeExpression = new CodeObjectCreateExpression(typeof(Guid), new CodeExpression[]
				{
					new CodePrimitiveExpression(jnsdl.a().ToString())
				});
				CodeExpression codeExpression2 = new CodeObjectCreateExpression(typeof(Guid), new CodeExpression[]
				{
					new CodePrimitiveExpression(jnsdl.b().a().ToString())
				});
				CodeExpression codeExpression3 = new CodePrimitiveExpression(jnsdl.a());
				CodeExpression codeExpression4 = new CodePrimitiveExpression(jnsdl.b());
				if (jnsdl.c())
				{
					CodeExpression codeExpression5 = new CodePrimitiveExpression(jnsdl.a());
					CodeExpression codeExpression6 = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(typeof(PanelGroupStyle)), jnsdl.a().ToString());
					CodeExpression value = new CodeMethodInvokeExpression(A_3, global::a.a("ᒪᓍᓍᒯᓕᓘᓊᓝᓒᓗᓐᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[]
					{
						codeExpression,
						codeExpression2,
						codeExpression6,
						codeExpression5,
						codeExpression3,
						codeExpression4
					});
					A_2.Add(value);
					this.d(jnsdl.a(), A_2, A_3);
				}
				else
				{
					CodeExpression value = new CodeMethodInvokeExpression(A_3, global::a.a("ᒪᓍᓍᒯᓕᓘᓊᓝᓒᓗᓐᒹᓊᓗᓎᓕᒲᓗᓏᓘ"), new CodeExpression[]
					{
						codeExpression,
						codeExpression2,
						codeExpression3,
						codeExpression4
					});
					A_2.Add(value);
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002F00 File Offset: 0x00001100
		private void a(UIPanelManager A_1, UIPanelCollection A_2, CodeStatementCollection A_3)
		{
			foreach (object obj in ((IEnumerable)A_2))
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase.Site != null)
				{
					CodeFieldReferenceExpression targetObject = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), uipanelBase.Site.Name);
					CodeExpression left = new CodePropertyReferenceExpression(targetObject, global::a.a("ᒲᓍ"));
					Guid id = uipanelBase.Id;
					CodeStatement value = new CodeAssignStatement(left, new CodeObjectCreateExpression(typeof(Guid), new CodeExpression[]
					{
						new CodePrimitiveExpression(id.ToString())
					}));
					A_3.Add(value);
					if (uipanelBase is UIPanelGroup)
					{
						if (((UIPanelGroup)uipanelBase).StaticGroup)
						{
							targetObject = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), uipanelBase.Site.Name);
							CodeExpression left2 = new CodePropertyReferenceExpression(targetObject, global::a.a("ᒼᓝᓊᓝᓒᓌᒰᓛᓘᓞᓙ"));
							value = new CodeAssignStatement(left2, new CodePrimitiveExpression(true));
							A_3.Add(value);
						}
						this.a(A_1, ((UIPanelGroup)uipanelBase).Panels, A_3);
					}
					targetObject = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), ((Component)uipanelBase.au()).Site.Name);
					CodeExpression codeExpression = new CodePropertyReferenceExpression(targetObject, global::a.a("ᒹᓊᓗᓎᓕᓜ"));
					codeExpression = new CodeMethodInvokeExpression(codeExpression, global::a.a("ᒪᓍᓍ"), new CodeExpression[]
					{
						new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), uipanelBase.Site.Name)
					});
					A_3.Add(codeExpression);
				}
			}
		}

		// Token: 0x04000001 RID: 1
		private UIPanelManager a;
	}
}
