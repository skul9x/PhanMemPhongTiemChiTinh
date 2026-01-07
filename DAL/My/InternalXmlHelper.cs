using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace DataAccessLayer.My
{
	// Token: 0x02000007 RID: 7
	[EditorBrowsable(EditorBrowsableState.Never)]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	internal sealed class InternalXmlHelper
	{
		// Token: 0x06000011 RID: 17 RVA: 0x000022D8 File Offset: 0x000006D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		private InternalXmlHelper()
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000022E4 File Offset: 0x000006E4
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002344 File Offset: 0x00000744
		public static string Value
		{
			get
			{
				try
				{
					IEnumerator<XElement> enumerator = source.GetEnumerator();
					if (enumerator.MoveNext())
					{
						XElement xelement = enumerator.Current;
						return xelement.Value;
					}
				}
				finally
				{
					IEnumerator<XElement> enumerator;
					bool flag = enumerator != null;
					if (flag)
					{
						enumerator.Dispose();
					}
				}
				return null;
			}
			set
			{
				try
				{
					IEnumerator<XElement> enumerator = source.GetEnumerator();
					if (enumerator.MoveNext())
					{
						XElement xelement = enumerator.Current;
						xelement.Value = value;
					}
				}
				finally
				{
					IEnumerator<XElement> enumerator;
					bool flag = enumerator != null;
					if (flag)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000023A4 File Offset: 0x000007A4
		// (set) Token: 0x06000015 RID: 21 RVA: 0x0000240C File Offset: 0x0000080C
		public static string AttributeValue
		{
			get
			{
				try
				{
					IEnumerator<XElement> enumerator = source.GetEnumerator();
					if (enumerator.MoveNext())
					{
						XElement xelement = enumerator.Current;
						return (string)xelement.Attribute(name);
					}
				}
				finally
				{
					IEnumerator<XElement> enumerator;
					bool flag = enumerator != null;
					if (flag)
					{
						enumerator.Dispose();
					}
				}
				return null;
			}
			set
			{
				try
				{
					IEnumerator<XElement> enumerator = source.GetEnumerator();
					if (enumerator.MoveNext())
					{
						XElement xelement = enumerator.Current;
						xelement.SetAttributeValue(name, value);
					}
				}
				finally
				{
					IEnumerator<XElement> enumerator;
					bool flag = enumerator != null;
					if (flag)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000246C File Offset: 0x0000086C
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000248C File Offset: 0x0000088C
		public static string AttributeValue
		{
			get
			{
				return (string)source.Attribute(name);
			}
			set
			{
				source.SetAttributeValue(name, value);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000249C File Offset: 0x0000089C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static XAttribute CreateAttribute(XName name, object value)
		{
			bool flag = value == null;
			XAttribute result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = new XAttribute(name, RuntimeHelpers.GetObjectValue(value));
			}
			return result;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000024C8 File Offset: 0x000008C8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static XAttribute CreateNamespaceAttribute(XName name, XNamespace ns)
		{
			XAttribute xattribute = new XAttribute(name, ns.NamespaceName);
			xattribute.AddAnnotation(ns);
			return xattribute;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000024F0 File Offset: 0x000008F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static object RemoveNamespaceAttributes(XNamespace[] ns, object obj)
		{
			bool flag = ns != null && obj != null;
			if (flag)
			{
				XElement xelement = obj as XElement;
				flag = (xelement != null);
				if (flag)
				{
					return InternalXmlHelper.RemoveNamespaceAttributes(ns, xelement);
				}
				IEnumerable enumerable = obj as IEnumerable;
				flag = (enumerable != null);
				if (flag)
				{
					return InternalXmlHelper.RemoveNamespaceAttributes(ns, enumerable);
				}
			}
			return obj;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002550 File Offset: 0x00000950
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IEnumerable RemoveNamespaceAttributes(XNamespace[] ns, IEnumerable obj)
		{
			bool flag = ns != null && obj != null;
			IEnumerable result;
			if (flag)
			{
				IEnumerable<XElement> enumerable = obj as IEnumerable<XElement>;
				flag = (enumerable != null);
				if (flag)
				{
					result = enumerable.Select(new Func<XElement, XElement>(new InternalXmlHelper.RemoveNamespaceAttributesClosure(ns).ProcessXElement));
				}
				else
				{
					result = obj.Cast<object>().Select(new Func<object, object>(new InternalXmlHelper.RemoveNamespaceAttributesClosure(ns).ProcessObject));
				}
			}
			else
			{
				result = obj;
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000025C4 File Offset: 0x000009C4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static XElement RemoveNamespaceAttributes(XNamespace[] ns, XElement e)
		{
			bool flag = ns != null && e != null;
			checked
			{
				if (flag)
				{
					XAttribute nextAttribute;
					for (XAttribute xattribute = e.FirstAttribute; xattribute != null; xattribute = nextAttribute)
					{
						nextAttribute = xattribute.NextAttribute;
						flag = xattribute.IsNamespaceDeclaration;
						if (flag)
						{
							XNamespace xnamespace = xattribute.Annotation<XNamespace>();
							flag = (xnamespace != null);
							if (flag)
							{
								int num = ns.Length - 1;
								int num2 = 0;
								int num3 = num;
								int num4 = num2;
								for (;;)
								{
									int num5 = num4;
									int num6 = num3;
									if (num5 > num6)
									{
										goto IL_7D;
									}
									flag = (xnamespace == ns[num4]);
									if (flag)
									{
										break;
									}
									num4++;
								}
								xattribute.Remove();
							}
							IL_7D:;
						}
					}
				}
				return e;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002668 File Offset: 0x00000A68
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static XNamespace GetNamespace(ref XNamespace xns, string ns)
		{
			bool flag = xns == null;
			if (flag)
			{
				xns = XNamespace.Get(ns);
			}
			return xns;
		}

		// Token: 0x02000008 RID: 8
		[CompilerGenerated]
		[DebuggerNonUserCode]
		[EditorBrowsable(EditorBrowsableState.Never)]
		private sealed class RemoveNamespaceAttributesClosure
		{
			// Token: 0x0600001E RID: 30 RVA: 0x00002690 File Offset: 0x00000A90
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal RemoveNamespaceAttributesClosure(XNamespace[] ns)
			{
				this.m_ns = ns;
			}

			// Token: 0x0600001F RID: 31 RVA: 0x000026A4 File Offset: 0x00000AA4
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal XElement ProcessXElement(XElement elem)
			{
				return InternalXmlHelper.RemoveNamespaceAttributes(this.m_ns, elem);
			}

			// Token: 0x06000020 RID: 32 RVA: 0x000026C4 File Offset: 0x00000AC4
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal object ProcessObject(object obj)
			{
				XElement xelement = obj as XElement;
				bool flag = xelement != null;
				object result;
				if (flag)
				{
					result = InternalXmlHelper.RemoveNamespaceAttributes(this.m_ns, xelement);
				}
				else
				{
					result = obj;
				}
				return result;
			}

			// Token: 0x04000006 RID: 6
			private readonly XNamespace[] m_ns;
		}
	}
}
