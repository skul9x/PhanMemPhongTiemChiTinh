using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000015 RID: 21
	[ReflectionPermission(SecurityAction.Demand, Flags = ReflectionPermissionFlag.NoFlags)]
	public class ReportSourceConverter : StringConverter
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00005790 File Offset: 0x00004790
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			TypeConverter.StandardValuesCollection standardValues = this.cachedReportConverter.GetStandardValues(context);
			TypeConverter.StandardValuesCollection standardValues2 = this.proxyListConverter.GetStandardValues(context);
			TypeConverter.StandardValuesCollection standardValues3 = this.enterpriseListConverter.GetStandardValues(context);
			TypeConverter.StandardValuesCollection standardValues4 = this.reportDocListConverter.GetStandardValues(context);
			ArrayList arrayList = new ArrayList();
			if (Type.GetType("CrystalDecisions.CrystalReports.Engine.ReportClass, CrystalDecisions.CrystalReports.Engine, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304") != null)
			{
				TypeConverter.StandardValuesCollection standardValues5 = this.reportListConverter.GetStandardValues(context);
				foreach (object obj in standardValues5)
				{
					if (obj != null)
					{
						arrayList.Add(this.GetDataBinding(context, obj));
					}
				}
			}
			foreach (object obj2 in standardValues4)
			{
				if (obj2 != null && !(obj2 is ReportClass))
				{
					arrayList.Add(this.GetDataBinding(context, obj2));
				}
			}
			foreach (object obj3 in standardValues)
			{
				if (obj3 != null)
				{
					arrayList.Add(this.GetDataBinding(context, obj3));
				}
			}
			foreach (object obj4 in standardValues2)
			{
				if (obj4 != null)
				{
					arrayList.Add(this.GetDataBinding(context, obj4));
				}
			}
			foreach (object obj5 in standardValues3)
			{
				if (obj5 != null)
				{
					arrayList.Add(this.GetDataBinding(context, obj5));
				}
			}
			Type type = Type.GetType("CrystalDecisions.ReportAppServer.EnterpriseReportDocument, CrystalDecisions.ReportSource, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304");
			if (type != null)
			{
				TypeConverter.StandardValuesCollection standardValues6 = this.eromListConverter.GetStandardValues(context);
				foreach (object obj6 in standardValues6)
				{
					if (obj6 != null)
					{
						arrayList.Add(this.GetDataBinding(context, obj6));
					}
				}
			}
			Type type2 = Type.GetType(ReportSourceConverter.ProjectItemTypeName);
			if (type2 != null)
			{
				object service = context.GetService(type2);
				if (service != null)
				{
					object propertyValue = this.GetPropertyValue(type2, service, "ContainingProject");
					if (propertyValue != null)
					{
						string basePhysicalDir = string.Empty;
						Type type3 = Type.GetType(ReportSourceConverter.ProjectTypeName);
						string text = this.GetPropertyValue(type3, propertyValue, "FullName") as string;
						if (text != null && !text.StartsWith("http:"))
						{
							basePhysicalDir = Path.GetDirectoryName(text);
						}
						IEnumerable projItems = this.GetPropertyValue(type3, propertyValue, "ProjectItems") as IEnumerable;
						this.AddReportInItems(arrayList, basePhysicalDir, projItems, string.Empty);
					}
				}
			}
			return new TypeConverter.StandardValuesCollection(arrayList);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005B9C File Offset: 0x00004B9C
		private object GetPropertyValue(Type curType, object o, string propName)
		{
			Type type = curType;
			if (type == null)
			{
				type = o.GetType();
			}
			PropertyInfo property = type.GetProperty(propName);
			object result;
			if (property != null)
			{
				object value = property.GetValue(o, null);
				result = value;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005BE8 File Offset: 0x00004BE8
		private void AddReportInItems(ArrayList objList, string basePhysicalDir, IEnumerable projItems, string basePath)
		{
			if (projItems != null)
			{
				Type type = Type.GetType(ReportSourceConverter.ProjectItemTypeName);
				if (type != null)
				{
					foreach (object obj in projItems)
					{
						string path = this.GetPropertyValue(type, obj, "Name") as string;
						string text = Path.Combine(basePath, path);
						string text2 = Path.Combine(basePhysicalDir, text);
						bool flag = false;
						if (text2.StartsWith("http:"))
						{
							object[] parameters = new object[]
							{
								1
							};
							MethodInfo method = type.GetMethod("get_FileNames");
							string text3 = method.Invoke(obj, parameters) as string;
							if (text3 != null)
							{
								flag = text3.EndsWith("\\");
							}
						}
						else
						{
							flag = Directory.Exists(text2);
						}
						IEnumerable projItems2 = this.GetPropertyValue(type, obj, "ProjectItems") as IEnumerable;
						if (!flag)
						{
							object propertyValue = this.GetPropertyValue(type, obj, "FileCodeModel");
							if (propertyValue != null)
							{
								Type type2 = Type.GetType(ReportSourceConverter.FileCodeModelTypeName);
								IEnumerable enumerable = this.GetPropertyValue(type2, propertyValue, "CodeElements") as IEnumerable;
								if (enumerable != null)
								{
									foreach (object element in enumerable)
									{
										this.FindReportClasses(element, objList);
									}
								}
							}
							this.AddReportInItems(objList, basePhysicalDir, projItems2, basePath);
						}
						else
						{
							this.AddReportInItems(objList, basePhysicalDir, projItems2, text);
						}
					}
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005E14 File Offset: 0x00004E14
		private void FindReportClasses(object element, ArrayList objList)
		{
			if (element != null)
			{
				Type type = Type.GetType(ReportSourceConverter.CodeElementTypeName);
				if (type != null)
				{
					object propertyValue = this.GetPropertyValue(type, element, "Kind");
					object objB = null;
					object objB2 = null;
					Type type2 = Type.GetType(ReportSourceConverter.vsCMElementTypeName);
					if (type2 != null)
					{
						FieldInfo field = type2.GetField("vsCMElementClass");
						objB = field.GetValue(null);
						field = type2.GetField("vsCMElementNamespace");
						objB2 = field.GetValue(null);
					}
					if (object.Equals(propertyValue, objB))
					{
						Type type3 = Type.GetType(ReportSourceConverter.CodeTypeName);
						IEnumerable enumerable = this.GetPropertyValue(type3, element, "Bases") as IEnumerable;
						if (enumerable != null)
						{
							foreach (object o in enumerable)
							{
								object propertyValue2 = this.GetPropertyValue(type, o, "Kind");
								if (propertyValue2 != null)
								{
									string a = this.GetPropertyValue(type, o, "Name") as string;
									if (object.Equals(propertyValue2, objB) && a == "ReportClass")
									{
										string typeName = this.GetPropertyValue(type, element, "FullName") as string;
										Type type4 = Type.GetType(typeName);
										objList.Add(type4.ToString());
									}
								}
							}
						}
						IEnumerable enumerable2 = this.GetPropertyValue(type, element, "Children") as IEnumerable;
						if (enumerable2 != null)
						{
							foreach (object obj in enumerable2)
							{
								object propertyValue3 = this.GetPropertyValue(type, obj, "Kind");
								if (object.Equals(propertyValue3, objB))
								{
									this.FindReportClasses(obj, objList);
								}
							}
						}
					}
					else if (object.Equals(propertyValue, objB2))
					{
						IEnumerable enumerable2 = this.GetPropertyValue(type, element, "Children") as IEnumerable;
						if (enumerable2 != null)
						{
							foreach (object obj in enumerable2)
							{
								this.FindReportClasses(obj, objList);
							}
						}
					}
				}
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000060F8 File Offset: 0x000050F8
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000610C File Offset: 0x0000510C
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00006120 File Offset: 0x00005120
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type type)
		{
			return base.CanConvertFrom(context, type);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000613C File Offset: 0x0000513C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return base.CanConvertTo(context, type);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00006158 File Offset: 0x00005158
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object o)
		{
			return base.ConvertFrom(context, culture, o);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00006174 File Offset: 0x00005174
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object o, Type type)
		{
			return base.ConvertTo(context, culture, o, type);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00006194 File Offset: 0x00005194
		private object GetDataBinding(ITypeDescriptorContext context, object o)
		{
			object result;
			if (this.IsWebApplication(context))
			{
				string text = o.ToString();
				result = text.Substring(0, text.IndexOf(" ["));
			}
			else
			{
				result = o;
			}
			return result;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000061D4 File Offset: 0x000051D4
		protected bool IsWebApplication(ITypeDescriptorContext context)
		{
			Type type = Type.GetType("CrystalDecisions.Web.CrystalReportViewerBase");
			bool result;
			if (type != null && type.IsInstanceOfType(context.Instance))
			{
				result = true;
			}
			else
			{
				type = Type.GetType("CrystalDecisions.Web.Mobile.MobileCrystalReportPartsViewer");
				result = (type != null && type.IsInstanceOfType(context.Instance));
			}
			return result;
		}

		// Token: 0x0400003F RID: 63
		private const string REPORT_FILE_EXT = ".rpt";

		// Token: 0x04000040 RID: 64
		private ReferenceConverter reportListConverter = new ReferenceConverter(Type.GetType("CrystalDecisions.CrystalReports.Engine.ReportClass, CrystalDecisions.CrystalReports.Engine, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"));

		// Token: 0x04000041 RID: 65
		private ReferenceConverter reportDocListConverter = new ReferenceConverter(Type.GetType("CrystalDecisions.CrystalReports.Engine.ReportDocument, CrystalDecisions.CrystalReports.Engine, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"));

		// Token: 0x04000042 RID: 66
		private ReferenceConverter eromListConverter = new ReferenceConverter(Type.GetType("CrystalDecisions.ReportAppServer.EnterpriseReportDocument, CrystalDecisions.ReportSource, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"));

		// Token: 0x04000043 RID: 67
		private ReferenceConverter cachedReportConverter = new ReferenceConverter(typeof(ICachedReport));

		// Token: 0x04000044 RID: 68
		private ReferenceConverter proxyListConverter = new ReferenceConverter(typeof(SoapHttpClientProtocol));

		// Token: 0x04000045 RID: 69
		private ReferenceConverter enterpriseListConverter = new ReferenceConverter(typeof(IReportComponent));

		// Token: 0x04000046 RID: 70
		private static readonly string ProjectItemTypeName = "EnvDTE.ProjectItem, EnvDTE, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x04000047 RID: 71
		private static readonly string ProjectTypeName = "EnvDTE.Project, EnvDTE, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x04000048 RID: 72
		private static readonly string CodeElementTypeName = "EnvDTE.CodeElement, EnvDTE, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x04000049 RID: 73
		private static readonly string vsCMElementTypeName = "EnvDTE.vsCMElement, EnvDTE, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x0400004A RID: 74
		private static readonly string FileCodeModelTypeName = "EnvDTE.FileCodeModel, EnvDTE, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x0400004B RID: 75
		private static readonly string CodeTypeName = "EnvDTE.CodeType, EnvDTE, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
	}
}
