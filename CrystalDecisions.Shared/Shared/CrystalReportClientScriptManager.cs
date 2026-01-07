using System;
using System.Reflection;
using System.Web.UI;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200000A RID: 10
	public class CrystalReportClientScriptManager
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00003B34 File Offset: 0x00002B34
		public static void RegisterStartupScript(Control control, string key, string script, bool addScriptTags)
		{
			if (CrystalReportClientScriptManager.typeScriptManager != null)
			{
				Type[] types = new Type[]
				{
					typeof(Control),
					typeof(Type),
					typeof(string),
					typeof(string),
					typeof(bool)
				};
				MethodInfo method = CrystalReportClientScriptManager.typeScriptManager.GetMethod("RegisterStartupScript", types);
				object[] parameters = new object[]
				{
					control,
					control.GetType(),
					key,
					script,
					addScriptTags
				};
				method.Invoke(null, parameters);
			}
			else if (!control.Page.ClientScript.IsStartupScriptRegistered(control.GetType(), key))
			{
				control.Page.ClientScript.RegisterStartupScript(control.GetType(), key, script, addScriptTags);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003C28 File Offset: 0x00002C28
		public static void RegisterHiddenField(Control control, string hiddenFieldName, string hiddenFieldInitialValue)
		{
			if (CrystalReportClientScriptManager.typeScriptManager != null)
			{
				Type[] types = new Type[]
				{
					typeof(Control),
					typeof(string),
					typeof(string)
				};
				MethodInfo method = CrystalReportClientScriptManager.typeScriptManager.GetMethod("RegisterHiddenField", types);
				object[] parameters = new object[]
				{
					control,
					hiddenFieldName,
					hiddenFieldInitialValue
				};
				method.Invoke(null, parameters);
			}
			else
			{
				control.Page.ClientScript.RegisterHiddenField(hiddenFieldName, hiddenFieldInitialValue);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003CC4 File Offset: 0x00002CC4
		public static void RegisterClientScriptInclude(Control control, string key, string url)
		{
			if (CrystalReportClientScriptManager.typeScriptManager != null)
			{
				Type[] types = new Type[]
				{
					typeof(Control),
					typeof(Type),
					typeof(string),
					typeof(string)
				};
				MethodInfo method = CrystalReportClientScriptManager.typeScriptManager.GetMethod("RegisterClientScriptInclude", types);
				object[] parameters = new object[]
				{
					control,
					control.GetType(),
					key,
					url
				};
				method.Invoke(null, parameters);
			}
			else if (!control.Page.ClientScript.IsClientScriptIncludeRegistered(control.GetType(), key))
			{
				control.Page.ClientScript.RegisterClientScriptInclude(control.GetType(), key, url);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003DA0 File Offset: 0x00002DA0
		public static void RegisterClientScriptBlock(Control control, string key, string script, bool addScriptTags)
		{
			if (CrystalReportClientScriptManager.typeScriptManager != null)
			{
				Type[] types = new Type[]
				{
					typeof(Control),
					typeof(Type),
					typeof(string),
					typeof(string),
					typeof(bool)
				};
				MethodInfo method = CrystalReportClientScriptManager.typeScriptManager.GetMethod("RegisterClientScriptBlock", types);
				object[] parameters = new object[]
				{
					control,
					control.GetType(),
					key,
					script,
					addScriptTags
				};
				method.Invoke(null, parameters);
			}
			else if (!control.Page.ClientScript.IsClientScriptBlockRegistered(control.GetType(), key))
			{
				control.Page.ClientScript.RegisterClientScriptBlock(control.GetType(), key, script, addScriptTags);
			}
		}

		// Token: 0x0400003E RID: 62
		private static Type typeScriptManager = null;
	}
}
