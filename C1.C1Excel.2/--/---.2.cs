using System;
using System.ComponentModel;
using System.Reflection;
using System.Reflection.Emit;
using C1.Util.Licensing;
using Microsoft.Win32;

namespace \u0007\u0004\u0002
{
	// Token: 0x020000A3 RID: 163
	internal class \u000E\u0004\u0002 : LicenseProvider
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x00033C44 File Offset: 0x00030444
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			return \u000E\u0004\u0002.\u0097\u0004\u0002(type, instance);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00033C50 File Offset: 0x00030450
		internal static \u000F\u0004\u0002 \u0097\u0004\u0002(Type type, object instance)
		{
			return \u000E\u0004\u0002.\u0097\u0004\u0002(type, instance, true);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00033C5C File Offset: 0x0003045C
		internal static \u000F\u0004\u0002 \u0097\u0004\u0002(Type type, object instance, bool showNagDialog)
		{
			LicenseContext currentContext = LicenseManager.CurrentContext;
			bool flag = \u000E\u0004\u0002.\u009E\u0004\u0002(currentContext);
			\u000F\u0004\u0002 u000F_u0004_u = flag ? \u000E\u0004\u0002.\u0098\u0004\u0002(type, currentContext) : \u000E\u0004\u0002.\u0099\u0004\u0002(type, currentContext);
			if (!u000F_u0004_u.IsValid)
			{
				if (flag && currentContext.UsageMode == LicenseUsageMode.Runtime)
				{
					\u000E\u0004\u0002.\u0001 = true;
				}
				if (!flag && \u000E\u0004\u0002.\u009D\u0004\u0002(instance))
				{
					\u000E\u0004\u0002.\u0001 = true;
					u000F_u0004_u.IsLocalHost = true;
				}
				if (!flag && !\u000E\u0004\u0002.\u0001)
				{
					try
					{
						string name = "Software\\ComponentOne\\RuntimeLicenseCheck";
						using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name, false))
						{
							if (registryKey != null)
							{
								\u000F\u0004\u0002 u000F_u0004_u2 = \u000E\u0004\u0002.\u0098\u0004\u0002(type, currentContext);
								if (u000F_u0004_u2.IsValid)
								{
									\u000E\u0004\u0002.\u0001 = true;
								}
							}
						}
					}
					catch
					{
					}
				}
			}
			if (!u000F_u0004_u.IsValid && !\u000E\u0004\u0002.\u0001)
			{
				if (showNagDialog && Environment.UserInteractive)
				{
					try
					{
						\u000E\u0004\u0002.\u0098\u0080\u0002(type, u000F_u0004_u, flag);
						\u000E\u0004\u0002.\u0001 = true;
					}
					catch
					{
					}
				}
				if (!\u000E\u0004\u0002.\u0001)
				{
					u000F_u0004_u.ShouldNag = true;
					\u000E\u0004\u0002.\u0001 = true;
				}
			}
			return u000F_u0004_u;
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00033D74 File Offset: 0x00030574
		internal static void \u0098\u0080\u0002(Type type, \u000F\u0004\u0002 li, bool designTime)
		{
			string text = string.Format("nag_{0}", type.Assembly).GetHashCode().ToString();
			string text2 = DateTime.Today.ToShortDateString().GetHashCode().ToString();
			string str = text + text2;
			string text3 = "Software\\ComponentOne\\UsageData";
			if (li.EvaluationDaysLeft > 0)
			{
				if (string.IsInterned(str) != null)
				{
					return;
				}
				try
				{
					RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(text3, false);
					if (registryKey != null)
					{
						string a = registryKey.GetValue(text) as string;
						if (a == text2)
						{
							return;
						}
					}
				}
				catch
				{
				}
			}
			\u000E\u0004\u0002.ShowAboutBox(type, li, designTime);
			if (designTime)
			{
				string.Intern(str);
				try
				{
					RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey(text3);
					if (registryKey2 != null)
					{
						registryKey2.SetValue(text, text2);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00033E5C File Offset: 0x0003065C
		internal static \u000F\u0004\u0002 \u0097\u0004\u0002(Type type, object instance, Assembly callingAsm, string runtimeKey)
		{
			if (!\u000E\u0004\u0002.\u009C\u0004\u0002(callingAsm))
			{
				return new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0003);
			}
			try
			{
				\u001A\u0004\u0002 u001A_u0004_u = new \u001A\u0004\u0002();
				u001A_u0004_u.RuntimeKey = runtimeKey;
				Assembly assembly = type.Assembly;
				foreach (C1ProductInfoAttribute c1ProductInfoAttribute in assembly.GetCustomAttributes(typeof(C1ProductInfoAttribute), true))
				{
					if (c1ProductInfoAttribute.ProductCode == u001A_u0004_u.ProductCode)
					{
						return new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0001, u001A_u0004_u);
					}
				}
			}
			catch
			{
			}
			return new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0003);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00033EFC File Offset: 0x000306FC
		internal static \u000F\u0004\u0002 \u0098\u0004\u0002(Type type, LicenseContext context)
		{
			\u001A\u0004\u0002 u001A_u0004_u = \u001A\u0004\u0002.\u0016\u0006\u0002(type);
			if (u001A_u0004_u == null)
			{
				return new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0003);
			}
			if (u001A_u0004_u.IsExpired)
			{
				return new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0002, u001A_u0004_u);
			}
			if (context != null)
			{
				context.SetSavedLicenseKey(type, u001A_u0004_u.RuntimeKey);
			}
			return new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0001, u001A_u0004_u);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00033F44 File Offset: 0x00030744
		internal static \u000F\u0004\u0002 \u0099\u0004\u0002(Type type, LicenseContext context)
		{
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			string text = \u0010\u0004\u0002.\u0011\u0005\u0002(context, type, entryAssembly);
			if (text == null)
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				Array.Reverse(assemblies);
				foreach (Assembly resAsm in assemblies)
				{
					if (!(entryAssembly is AssemblyBuilder))
					{
						text = \u0010\u0004\u0002.\u0011\u0005\u0002(context, type, resAsm);
						if (text != null)
						{
							break;
						}
					}
				}
			}
			if (text == null)
			{
				return new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0003);
			}
			try
			{
				return new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0001, new \u001A\u0004\u0002
				{
					RuntimeKey = text
				});
			}
			catch
			{
			}
			return new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0003);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00033FE8 File Offset: 0x000307E8
		internal static void ShowAboutBox(object instance)
		{
			Type type = \u000E\u0004\u0002.\u009B\u0004\u0002(instance);
			if (type != null)
			{
				\u000E\u0004\u0002.ShowAboutBox(type, null);
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00034008 File Offset: 0x00030808
		private static void ShowAboutBox(Type type, \u000F\u0004\u0002 licInfo)
		{
			using (\u0006\u0004\u0002 u0006_u0004_u = new \u0006\u0004\u0002(type, licInfo))
			{
				u0006_u0004_u.ShowDialog();
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00034040 File Offset: 0x00030840
		internal static void ShowAboutBox(Type type, \u000F\u0004\u0002 licInfo, bool designTime)
		{
			using (\u0006\u0004\u0002 u0006_u0004_u = new \u0006\u0004\u0002(type, licInfo, designTime))
			{
				u0006_u0004_u.ShowDialog();
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0003407C File Offset: 0x0003087C
		internal static Type \u009B\u0004\u0002(object instance)
		{
			Type type = instance.GetType();
			while (type != null && type != typeof(object))
			{
				if (\u000E\u0004\u0002.\u009C\u0004\u0002(type.Assembly))
				{
					return type;
				}
				type = type.BaseType;
			}
			return null;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x000340BC File Offset: 0x000308BC
		private static bool \u009C\u0004\u0002(Assembly asm)
		{
			foreach (Attribute attribute in asm.GetCustomAttributes(false))
			{
				if (attribute.GetType().Name == "C1ProductInfoAttribute")
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00034108 File Offset: 0x00030908
		private static bool \u009D\u0004\u0002(object obj)
		{
			try
			{
				BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
				foreach (string name in "Context.Request.Url".Split(new char[]
				{
					'.'
				}))
				{
					if (obj != null)
					{
						PropertyInfo property = obj.GetType().GetProperty(name, bindingAttr);
						if (property != null)
						{
							obj = property.GetValue(obj, null);
						}
					}
				}
				if (obj != null)
				{
					string text = obj.ToString();
					return text.StartsWith("http://localhost", StringComparison.OrdinalIgnoreCase);
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x000341A0 File Offset: 0x000309A0
		private static bool \u009E\u0004\u0002(LicenseContext context)
		{
			if (context.UsageMode == LicenseUsageMode.Designtime)
			{
				return true;
			}
			try
			{
				return \u000E\u0004\u0002.\u009F\u0004\u0002();
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x000341D8 File Offset: 0x000309D8
		private static bool \u009F\u0004\u0002()
		{
			if (Environment.Version.Major >= 2)
			{
				AppDomainManager domainManager = AppDomain.CurrentDomain.DomainManager;
				if (domainManager != null)
				{
					string text = domainManager.ToString();
					return text.StartsWith("Microsoft.VisualStudio.") && text.EndsWith(".VsAppDomainManager");
				}
			}
			return false;
		}

		// Token: 0x0400061E RID: 1566
		private static bool \u0001;
	}
}
