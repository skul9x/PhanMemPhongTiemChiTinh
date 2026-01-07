using System;
using System.Collections;
using System.Globalization;
using System.Xml;

namespace Janus.Windows.Common.Layouts
{
	// Token: 0x0200001C RID: 28
	public class JanusLayoutMerger
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x000175A8 File Offset: 0x000165A8
		public void MergeLayouts(IJanusLayout mergedLayout, IJanusLayout parentLayout, IJanusLayout childLayout)
		{
			mergedLayout.LayoutString = this.a(parentLayout.LayoutString, childLayout.LayoutString);
			JanusLayoutReferenceCollection janusLayoutReferenceCollection = new JanusLayoutReferenceCollection();
			foreach (object obj in childLayout.LayoutReferences)
			{
				JanusLayoutReference janusLayoutReference = (JanusLayoutReference)obj;
				janusLayoutReferenceCollection.Add(new JanusLayoutReference(janusLayoutReference.ReferenceId, janusLayoutReference.Instance));
			}
			foreach (object obj2 in parentLayout.LayoutReferences)
			{
				JanusLayoutReference janusLayoutReference2 = (JanusLayoutReference)obj2;
				if (!janusLayoutReferenceCollection.Contains(janusLayoutReference2.ReferenceId))
				{
					janusLayoutReferenceCollection.Add(new JanusLayoutReference(janusLayoutReference2.ReferenceId, janusLayoutReference2.Instance));
				}
			}
			mergedLayout.LayoutReferences.Clear();
			foreach (object obj3 in janusLayoutReferenceCollection)
			{
				JanusLayoutReference reference = (JanusLayoutReference)obj3;
				mergedLayout.LayoutReferences.Add(reference);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00017700 File Offset: 0x00016700
		private bool a(string A_1)
		{
			return A_1 == null || A_1.Length == 0;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00017710 File Offset: 0x00016710
		private string a(string A_1, string A_2)
		{
			if (this.a(A_1))
			{
				return A_2;
			}
			if (this.a(A_2))
			{
				return A_1;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(A_1);
			XmlDocument xmlDocument2 = new XmlDocument();
			xmlDocument2.LoadXml(A_2);
			XmlNode xmlNode = this.a(xmlDocument, xmlDocument2);
			return xmlNode.OuterXml;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00017760 File Offset: 0x00016760
		internal XmlNode a(XmlDocument A_1, XmlDocument A_2)
		{
			if (A_1.DocumentElement.Name != A_2.DocumentElement.Name)
			{
				throw new InvalidOperationException(global::a.a("ᒶᓎᓛᓐᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓍᓘᓗᓎᒉᓠᓒᓝᓑᒉᓍᓒᓏᓏᓎᓛᓎᓗᓝᒉᓝᓢᓙᓎᓜᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜ"));
			}
			XmlNode result;
			if (JanusLayoutMerger.a(A_2) == 2)
			{
				result = this.b(A_1.DocumentElement, A_2.DocumentElement, null, false, false);
			}
			else
			{
				result = this.a(A_1.DocumentElement, A_2.DocumentElement, null, false, false);
			}
			return result;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000177D4 File Offset: 0x000167D4
		private XmlNode a(XmlNode A_1, XmlNode A_2, XmlDocument A_3, bool A_4, bool A_5)
		{
			XmlNode xmlNode = null;
			if (A_3 != null)
			{
				if (A_5)
				{
					xmlNode = A_3.ImportNode(A_2, false);
				}
				else
				{
					xmlNode = A_3.ImportNode(A_1, false);
				}
			}
			else if (A_5)
			{
				xmlNode = A_2.CloneNode(false);
			}
			else
			{
				xmlNode = A_1.CloneNode(false);
			}
			if (!A_4)
			{
				foreach (object obj in A_1.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					string a_ = JanusLayoutMerger.a(xmlNode2, global::a.a("ᒲᒭ"));
					if (JanusLayoutMerger.a(A_2, xmlNode2.Name, a_) == null)
					{
						xmlNode.AppendChild(xmlNode.OwnerDocument.ImportNode(xmlNode2, true));
					}
				}
			}
			foreach (object obj2 in A_2.ChildNodes)
			{
				XmlNode xmlNode3 = (XmlNode)obj2;
				string a_2 = JanusLayoutMerger.a(xmlNode3, global::a.a("ᒲᒭ"));
				XmlNode xmlNode4 = JanusLayoutMerger.a(A_1, xmlNode3.Name, a_2);
				if (xmlNode4 == null)
				{
					XmlNode newChild = xmlNode.OwnerDocument.ImportNode(xmlNode3, true);
					xmlNode.AppendChild(newChild);
				}
				else if (JanusLayoutMerger.a(xmlNode3, global::a.a("ᒾᓜᓎᒭᓎᓏᓊᓞᓕᓝ")) != global::a.a("ᓝᓛᓞᓎ"))
				{
					XmlNode newChild2 = this.a(xmlNode4, xmlNode3, xmlNode.OwnerDocument, false, true);
					xmlNode.AppendChild(newChild2);
				}
			}
			return xmlNode;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00017970 File Offset: 0x00016970
		public static bool IsIncrementalLayout(string layoutString)
		{
			if (layoutString.Length == 0)
			{
				return false;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(layoutString);
			string a = JanusLayoutMerger.a(xmlDocument.DocumentElement, global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕ"));
			return a == global::a.a("ᓝᓛᓞᓎ");
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000179BC File Offset: 0x000169BC
		private static int a(XmlDocument A_0)
		{
			if (A_0 == null)
			{
				return 1;
			}
			string a = JanusLayoutMerger.a(A_0.DocumentElement, global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒱᓊᓗᓍᓕᓎᓛᒿᓎᓛᓜᓒᓘᓗ"));
			if (a == global::a.a("ᒛᒗᒙ"))
			{
				return 2;
			}
			return 1;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000179FC File Offset: 0x000169FC
		public void CreateIncrementalLayout(IJanusLayout newLayout, IJanusLayout parentLayout, IJanusLayout childLayout)
		{
			newLayout.LayoutString = this.b(parentLayout.LayoutString, childLayout.LayoutString);
			JanusLayoutReferenceCollection janusLayoutReferenceCollection = new JanusLayoutReferenceCollection();
			foreach (object obj in childLayout.LayoutReferences)
			{
				JanusLayoutReference janusLayoutReference = (JanusLayoutReference)obj;
				janusLayoutReferenceCollection.Add(new JanusLayoutReference(janusLayoutReference.ReferenceId, janusLayoutReference.Instance));
			}
			foreach (object obj2 in parentLayout.LayoutReferences)
			{
				JanusLayoutReference janusLayoutReference2 = (JanusLayoutReference)obj2;
				if (janusLayoutReferenceCollection.Contains(janusLayoutReference2.ReferenceId))
				{
					JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
					janusLayoutWriter.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎ"), janusLayoutReference2);
					string a = janusLayoutWriter.ToString();
					janusLayoutWriter = new JanusLayoutWriter();
					janusLayoutWriter.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎ"), janusLayoutReferenceCollection[janusLayoutReference2.ReferenceId]);
					string b = janusLayoutWriter.ToString();
					if (a == b)
					{
						janusLayoutReferenceCollection.Remove(janusLayoutReference2.ReferenceId);
					}
				}
			}
			newLayout.LayoutReferences.Clear();
			foreach (object obj3 in janusLayoutReferenceCollection)
			{
				JanusLayoutReference reference = (JanusLayoutReference)obj3;
				newLayout.LayoutReferences.Add(reference);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00017BA0 File Offset: 0x00016BA0
		private string b(string A_1, string A_2)
		{
			if (A_1.Length == 0)
			{
				return A_2;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(A_1);
			XmlNode xmlNode;
			if (A_2.Length == 0)
			{
				xmlNode = xmlDocument.DocumentElement.CloneNode(false);
			}
			else
			{
				XmlDocument xmlDocument2 = new XmlDocument();
				xmlDocument2.LoadXml(A_2);
				xmlNode = this.b(xmlDocument, xmlDocument2);
			}
			return xmlNode.OuterXml;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00017BFC File Offset: 0x00016BFC
		private XmlNode b(XmlDocument A_1, XmlDocument A_2)
		{
			if (A_1.DocumentElement.Name != A_2.DocumentElement.Name)
			{
				throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓍᓘᓗᓎᒉᓒᓗᒉᓝᓠᓘᒉᓍᓒᓏᓏᓎᓛᓎᓗᓝᒉᓝᓢᓙᓎᓜᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜ"));
			}
			XmlNode xmlNode;
			if (!this.a(A_1.DocumentElement, A_2.DocumentElement))
			{
				xmlNode = this.b(A_1.DocumentElement, A_2.DocumentElement, null, false);
			}
			else
			{
				xmlNode = A_1.DocumentElement.CloneNode(false);
			}
			XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕ"));
			xmlAttribute.AppendChild(xmlNode.OwnerDocument.CreateTextNode(global::a.a("ᓝᓛᓞᓎ")));
			xmlNode.Attributes.Append(xmlAttribute);
			XmlAttribute xmlAttribute2 = xmlNode.OwnerDocument.CreateAttribute(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒱᓊᓗᓍᓕᓎᓛᒿᓎᓛᓜᓒᓘᓗ"));
			xmlAttribute2.AppendChild(xmlNode.OwnerDocument.CreateTextNode(global::a.a("ᒛᒗᒙ")));
			xmlNode.Attributes.Append(xmlAttribute2);
			return xmlNode;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00017CF0 File Offset: 0x00016CF0
		private XmlNode a(XmlNode A_1, XmlNode A_2, XmlDocument A_3, bool A_4)
		{
			if (!this.a(A_1, A_2))
			{
				XmlNode xmlNode = null;
				if (A_3 == null)
				{
					xmlNode = A_2.CloneNode(false);
				}
				else
				{
					xmlNode = A_3.ImportNode(A_2, false);
				}
				if (JanusLayoutMerger.a(A_1, global::a.a("ᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗ")) == global::a.a("ᓝᓛᓞᓎ"))
				{
					using (IEnumerator enumerator = A_2.ChildNodes.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							XmlNode xmlNode2 = (XmlNode)obj;
							string text = JanusLayoutMerger.a(xmlNode2, global::a.a("ᒲᒭ"));
							XmlNode xmlNode3 = JanusLayoutMerger.a(A_1, xmlNode2.Name, text);
							if (xmlNode3 == null)
							{
								XmlNode newChild = xmlNode.OwnerDocument.ImportNode(xmlNode2, true);
								xmlNode.AppendChild(newChild);
							}
							else if (xmlNode3.InnerXml != xmlNode2.InnerXml)
							{
								if (text != null)
								{
									XmlNode xmlNode4 = this.a(xmlNode3, xmlNode2, xmlNode.OwnerDocument, true);
									if (xmlNode4 != null)
									{
										xmlNode.AppendChild(xmlNode4);
									}
								}
								else
								{
									XmlNode newChild2 = xmlNode.OwnerDocument.ImportNode(xmlNode2, false);
									xmlNode.AppendChild(newChild2);
								}
							}
							else if (text != null)
							{
								XmlNode newChild3 = xmlNode.OwnerDocument.ImportNode(xmlNode2, false);
								xmlNode.AppendChild(newChild3);
							}
						}
						return xmlNode;
					}
				}
				foreach (object obj2 in A_1.ChildNodes)
				{
					XmlNode xmlNode5 = (XmlNode)obj2;
					string text2 = JanusLayoutMerger.a(xmlNode5, global::a.a("ᒲᒭ"));
					XmlNode xmlNode6 = JanusLayoutMerger.a(A_2, xmlNode5.Name, text2);
					if (xmlNode6 != null)
					{
						XmlNode xmlNode7 = this.a(xmlNode5, xmlNode6, xmlNode.OwnerDocument, false);
						if (xmlNode7 != null)
						{
							xmlNode.AppendChild(xmlNode7);
						}
					}
					else if (text2 == null)
					{
						XmlNode xmlNode8 = xmlNode.OwnerDocument.CreateNode(XmlNodeType.Element, xmlNode5.Name, null);
						XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute(global::a.a("ᒾᓜᓎᒭᓎᓏᓊᓞᓕᓝ"));
						xmlAttribute.AppendChild(xmlNode.OwnerDocument.CreateTextNode(global::a.a("ᓝᓛᓞᓎ")));
						xmlNode8.Attributes.Append(xmlAttribute);
						xmlNode.AppendChild(xmlNode8);
					}
				}
				foreach (object obj3 in A_2.ChildNodes)
				{
					XmlNode xmlNode9 = (XmlNode)obj3;
					string a_ = JanusLayoutMerger.a(xmlNode9, global::a.a("ᒲᒭ"));
					if (JanusLayoutMerger.a(A_1, xmlNode9.Name, a_) == null)
					{
						XmlNode newChild4 = xmlNode.OwnerDocument.ImportNode(xmlNode9, true);
						xmlNode.AppendChild(newChild4);
					}
				}
				return xmlNode;
			}
			return null;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00017FD0 File Offset: 0x00016FD0
		private static bool a(XmlNode A_0)
		{
			return A_0 != null && A_0.Attributes != null && A_0.Attributes.GetNamedItem(global::a.a("ᒷᓘᓗᒲᓗᓑᓎᓛᓒᓝᓎᓍ")) != null;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00018008 File Offset: 0x00017008
		private static string a(XmlNode A_0, string A_1)
		{
			if (A_0 == null || A_0.Attributes == null)
			{
				return null;
			}
			XmlNode namedItem = A_0.Attributes.GetNamedItem(A_1);
			if (namedItem != null)
			{
				return namedItem.FirstChild.Value;
			}
			return null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00018040 File Offset: 0x00017040
		internal static XmlNode a(XmlNode A_0, string A_1, string A_2)
		{
			if (A_0 == null)
			{
				return null;
			}
			if (A_2 == null)
			{
				using (IEnumerator enumerator = A_0.ChildNodes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						XmlNode xmlNode = (XmlNode)obj;
						if (string.Compare(xmlNode.Name, A_1, true, CultureInfo.InvariantCulture) == 0)
						{
							return xmlNode;
						}
					}
					goto IL_C2;
				}
			}
			foreach (object obj2 in A_0.ChildNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj2;
				string text = JanusLayoutMerger.a(xmlNode2, global::a.a("ᒲᒭ"));
				if (text != null && string.Compare(text, A_2, true, CultureInfo.InvariantCulture) == 0)
				{
					return xmlNode2;
				}
			}
			IL_C2:
			return null;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00018130 File Offset: 0x00017130
		private bool a(XmlNode A_1, XmlNode A_2)
		{
			return string.Compare(A_1.OuterXml, A_2.OuterXml, true, CultureInfo.InvariantCulture) == 0;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0001815C File Offset: 0x0001715C
		private XmlNode b(XmlNode A_1, XmlNode A_2, XmlDocument A_3, bool A_4)
		{
			if (!this.a(A_1, A_2))
			{
				XmlNode xmlNode = null;
				if (A_3 == null)
				{
					xmlNode = A_2.CloneNode(false);
				}
				else
				{
					xmlNode = A_3.ImportNode(A_2, false);
				}
				if (JanusLayoutMerger.a(A_1, global::a.a("ᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗ")) == global::a.a("ᓝᓛᓞᓎ"))
				{
					foreach (object obj in A_2.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						string text = JanusLayoutMerger.a(xmlNode2, global::a.a("ᒲᒭ"));
						XmlNode xmlNode3 = JanusLayoutMerger.a(A_1, xmlNode2.Name, text);
						if (xmlNode3 == null)
						{
							XmlNode xmlNode4 = xmlNode.OwnerDocument.ImportNode(xmlNode2, true);
							XmlAttribute node = xmlNode.OwnerDocument.CreateAttribute(global::a.a("ᒷᓘᓗᒲᓗᓑᓎᓛᓒᓝᓎᓍ"));
							xmlNode4.Attributes.Append(node);
							xmlNode.AppendChild(xmlNode4);
						}
						else if (xmlNode3.InnerXml != xmlNode2.InnerXml)
						{
							if (text != null)
							{
								XmlNode xmlNode5 = this.b(xmlNode3, xmlNode2, xmlNode.OwnerDocument, true);
								if (xmlNode5 != null)
								{
									xmlNode.AppendChild(xmlNode5);
								}
							}
							else
							{
								XmlNode newChild = xmlNode.OwnerDocument.ImportNode(xmlNode2, true);
								xmlNode.AppendChild(newChild);
							}
						}
						else if (text != null)
						{
							XmlNode newChild2 = xmlNode.OwnerDocument.ImportNode(xmlNode2, true);
							xmlNode.AppendChild(newChild2);
						}
					}
					int num = 0;
					using (IEnumerator enumerator2 = A_1.ChildNodes.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							XmlNode xmlNode6 = (XmlNode)obj2;
							string text2 = JanusLayoutMerger.a(xmlNode6, global::a.a("ᒲᒭ"));
							if (JanusLayoutMerger.a(A_2, xmlNode6.Name, text2) == null && text2 != null)
							{
								XmlNode xmlNode7 = xmlNode.OwnerDocument.CreateNode(XmlNodeType.Element, global::a.a("ᒭᓎᓕᓎᓝᓎᓍ") + num, null);
								XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute(global::a.a("ᒾᓜᓎᒭᓎᓏᓊᓞᓕᓝ"));
								xmlAttribute.AppendChild(xmlNode.OwnerDocument.CreateTextNode(global::a.a("ᓝᓛᓞᓎ")));
								xmlNode7.Attributes.Append(xmlAttribute);
								xmlAttribute = xmlNode.OwnerDocument.CreateAttribute(global::a.a("ᒲᒭ"));
								xmlAttribute.AppendChild(xmlNode.OwnerDocument.CreateTextNode(text2));
								xmlNode7.Attributes.Append(xmlAttribute);
								xmlNode.AppendChild(xmlNode7);
								num++;
							}
						}
						return xmlNode;
					}
				}
				foreach (object obj3 in A_1.ChildNodes)
				{
					XmlNode xmlNode8 = (XmlNode)obj3;
					string text3 = JanusLayoutMerger.a(xmlNode8, global::a.a("ᒲᒭ"));
					XmlNode xmlNode9 = JanusLayoutMerger.a(A_2, xmlNode8.Name, text3);
					if (xmlNode9 != null)
					{
						XmlNode xmlNode10 = this.b(xmlNode8, xmlNode9, xmlNode.OwnerDocument, false);
						if (xmlNode10 != null)
						{
							xmlNode.AppendChild(xmlNode10);
						}
					}
					else if (xmlNode8.NodeType != XmlNodeType.Text && text3 == null)
					{
						XmlNode xmlNode11 = xmlNode.OwnerDocument.CreateNode(XmlNodeType.Element, xmlNode8.Name, null);
						XmlAttribute xmlAttribute2 = xmlNode.OwnerDocument.CreateAttribute(global::a.a("ᒾᓜᓎᒭᓎᓏᓊᓞᓕᓝ"));
						xmlAttribute2.AppendChild(xmlNode.OwnerDocument.CreateTextNode(global::a.a("ᓝᓛᓞᓎ")));
						xmlNode11.Attributes.Append(xmlAttribute2);
						xmlNode.AppendChild(xmlNode11);
					}
				}
				foreach (object obj4 in A_2.ChildNodes)
				{
					XmlNode xmlNode12 = (XmlNode)obj4;
					string a_ = JanusLayoutMerger.a(xmlNode12, global::a.a("ᒲᒭ"));
					if (JanusLayoutMerger.a(A_1, xmlNode12.Name, a_) == null)
					{
						XmlNode newChild3 = xmlNode.OwnerDocument.ImportNode(xmlNode12, true);
						xmlNode.AppendChild(newChild3);
					}
				}
				return xmlNode;
			}
			return null;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000185D0 File Offset: 0x000175D0
		private XmlNode b(XmlNode A_1, XmlNode A_2, XmlDocument A_3, bool A_4, bool A_5)
		{
			XmlNode xmlNode = null;
			if (A_3 != null)
			{
				if (A_5)
				{
					xmlNode = A_3.ImportNode(A_2, false);
				}
				else
				{
					xmlNode = A_3.ImportNode(A_1, false);
				}
			}
			else if (A_5)
			{
				xmlNode = A_2.CloneNode(false);
			}
			else
			{
				xmlNode = A_1.CloneNode(false);
			}
			if (!A_4)
			{
				foreach (object obj in A_1.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					string a_ = JanusLayoutMerger.a(xmlNode2, global::a.a("ᒲᒭ"));
					XmlNode xmlNode3 = JanusLayoutMerger.a(A_2, xmlNode2.Name, a_);
					if (xmlNode3 == null)
					{
						xmlNode.AppendChild(xmlNode.OwnerDocument.ImportNode(xmlNode2, true));
					}
					else if (JanusLayoutMerger.a(xmlNode3, global::a.a("ᒾᓜᓎᒭᓎᓏᓊᓞᓕᓝ")) != global::a.a("ᓝᓛᓞᓎ"))
					{
						XmlNode xmlNode4;
						if (JanusLayoutMerger.a(xmlNode2, global::a.a("ᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗ")) == global::a.a("ᓝᓛᓞᓎ"))
						{
							xmlNode4 = this.b(xmlNode2, xmlNode3, xmlNode.OwnerDocument, true, true);
						}
						else if (xmlNode2.NodeType != XmlNodeType.Text)
						{
							xmlNode4 = this.b(xmlNode2, xmlNode3, xmlNode.OwnerDocument, false, false);
						}
						else
						{
							xmlNode4 = xmlNode.OwnerDocument.ImportNode(xmlNode3, true);
						}
						if (xmlNode4 != null)
						{
							xmlNode.AppendChild(xmlNode4);
						}
					}
				}
				using (IEnumerator enumerator2 = A_2.ChildNodes.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						XmlNode xmlNode5 = (XmlNode)obj2;
						if (xmlNode5.NodeType != XmlNodeType.Text)
						{
							string a_2 = JanusLayoutMerger.a(xmlNode5, global::a.a("ᒲᒭ"));
							XmlNode xmlNode6 = JanusLayoutMerger.a(A_1, xmlNode5.Name, a_2);
							if (xmlNode6 == null)
							{
								XmlNode newChild = xmlNode.OwnerDocument.ImportNode(xmlNode5, true);
								xmlNode.AppendChild(newChild);
							}
							else if (JanusLayoutMerger.a(xmlNode5, global::a.a("ᒾᓜᓎᒭᓎᓏᓊᓞᓕᓝ")) != global::a.a("ᓝᓛᓞᓎ"))
							{
								XmlNode newChild2 = this.b(xmlNode6, xmlNode5, xmlNode.OwnerDocument, false, true);
								xmlNode.AppendChild(newChild2);
							}
						}
					}
					return xmlNode;
				}
			}
			string text = this.a(A_2);
			bool flag = text != null;
			int num = 0;
			foreach (object obj3 in A_2.ChildNodes)
			{
				XmlNode xmlNode7 = (XmlNode)obj3;
				if (xmlNode7.NodeType != XmlNodeType.Text)
				{
					string a_3 = JanusLayoutMerger.a(xmlNode7, global::a.a("ᒲᒭ"));
					XmlNode xmlNode8 = JanusLayoutMerger.a(A_1, xmlNode7.Name, a_3);
					if (xmlNode8 == null)
					{
						if (JanusLayoutMerger.a(xmlNode7))
						{
							XmlNode newChild3;
							if (flag)
							{
								if (!xmlNode7.Name.ToUpper().StartsWith(text.ToUpper()))
								{
									newChild3 = xmlNode.OwnerDocument.ImportNode(xmlNode7, true);
								}
								else
								{
									newChild3 = JanusLayoutMerger.a(xmlNode.OwnerDocument, xmlNode7, text + num);
									num++;
								}
							}
							else
							{
								newChild3 = xmlNode.OwnerDocument.ImportNode(xmlNode7, true);
							}
							xmlNode.AppendChild(newChild3);
						}
					}
					else if (JanusLayoutMerger.a(xmlNode7, global::a.a("ᒾᓜᓎᒭᓎᓏᓊᓞᓕᓝ")) != global::a.a("ᓝᓛᓞᓎ"))
					{
						XmlNode xmlNode9 = this.b(xmlNode8, xmlNode7, xmlNode.OwnerDocument, false, true);
						if (flag)
						{
							xmlNode.AppendChild(JanusLayoutMerger.a(xmlNode.OwnerDocument, xmlNode9, text + num));
							num++;
						}
						else
						{
							xmlNode.AppendChild(xmlNode9);
						}
					}
				}
			}
			foreach (object obj4 in A_1.ChildNodes)
			{
				XmlNode xmlNode10 = (XmlNode)obj4;
				if (xmlNode10.NodeType == XmlNodeType.Element)
				{
					string a_4 = JanusLayoutMerger.a(xmlNode10, global::a.a("ᒲᒭ"));
					if (JanusLayoutMerger.a(A_2, xmlNode10.Name, a_4) == null)
					{
						if (flag)
						{
							XmlNode newChild4;
							if (!xmlNode10.Name.ToUpper().StartsWith(text.ToUpper()))
							{
								newChild4 = xmlNode.OwnerDocument.ImportNode(xmlNode10, true);
							}
							else
							{
								newChild4 = JanusLayoutMerger.a(xmlNode.OwnerDocument, xmlNode10, text + num);
							}
							xmlNode.AppendChild(newChild4);
						}
						else
						{
							xmlNode.AppendChild(xmlNode.OwnerDocument.ImportNode(xmlNode10, true));
						}
					}
				}
			}
			return xmlNode;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00018AC4 File Offset: 0x00017AC4
		private static XmlNode a(XmlDocument A_0, XmlNode A_1, string A_2)
		{
			XmlNode xmlNode = A_0.CreateElement(A_2);
			if (A_1.Attributes != null)
			{
				foreach (object obj in A_1.Attributes)
				{
					XmlAttribute node = (XmlAttribute)obj;
					XmlAttribute node2 = (XmlAttribute)A_0.ImportNode(node, true);
					xmlNode.Attributes.Append(node2);
				}
			}
			xmlNode.InnerXml = A_1.InnerXml;
			return xmlNode;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00018B54 File Offset: 0x00017B54
		private string a(XmlNode A_1)
		{
			string text = JanusLayoutMerger.a(A_1, global::a.a("ᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
			if (text != null)
			{
				text = text.ToUpper();
				if (text == global::a.a("ᒽᒻᒾᒮ"))
				{
					string text2 = JanusLayoutMerger.a(A_1, global::a.a("ᒮᓕᓎᓖᓎᓗᓝᒷᓊᓖᓎ"));
					if (string.IsNullOrEmpty(text2))
					{
						return null;
					}
					return text2;
				}
			}
			return null;
		}
	}
}
