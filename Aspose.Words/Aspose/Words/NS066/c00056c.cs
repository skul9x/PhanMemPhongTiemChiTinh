using System;
using System.Collections;
using System.IO;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS055;
using Aspose.Words.Reporting;
using Aspose.Words.Tables;

namespace Aspose.Words.NS066
{
	// Token: 0x020004F5 RID: 1269
	internal class c00056c
	{
		// Token: 0x06002EA0 RID: 11936 RVA: 0x0010E548 File Offset: 0x0010C748
		internal c00056c(Document doc)
		{
			this.f00055e = "";
			this.f000b9f = doc.FirstSection;
			this.f001a23 = doc.LastSection;
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x0010E580 File Offset: 0x0010C780
		internal c00056c(string regionName, Field fieldStart, Field fieldEnd)
		{
			this.f00055e = regionName;
			this.m000f1f(fieldStart.Start, fieldEnd.Start);
			this.f001737 = fieldStart;
			this.f001a26 = fieldEnd;
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x0010E5BC File Offset: 0x0010C7BC
		internal int m000909(MailMerge p0, IMailMergeDataSource p1)
		{
			this.f001a24 = p0;
			this.f001a25 = p1;
			this.f001624 = -1;
			this.f001a27 = new DocumentBuilder(this.f001a24.m000873());
			this.m000f20();
			this.m000f21();
			this.m000071();
			return this.f001624 + 1;
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x0010E610 File Offset: 0x0010C810
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06002EA4 RID: 11940 RVA: 0x0010E618 File Offset: 0x0010C818
		internal Node p00005b
		{
			get
			{
				return this.f000b9f;
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x0010E620 File Offset: 0x0010C820
		internal Node p00005c
		{
			get
			{
				return this.f001a23;
			}
		}

		// Token: 0x06002EA6 RID: 11942 RVA: 0x0010E628 File Offset: 0x0010C828
		private void m000f1f(Inline p0, Inline p1)
		{
			if (p0.ParentNode.NodeType != NodeType.Paragraph || p1.ParentNode.NodeType != NodeType.Paragraph)
			{
				throw new InvalidOperationException(string.Intern("Mail merge region start and end should be inside paragraphs."));
			}
			Paragraph paragraph = (Paragraph)p0.ParentNode;
			Paragraph paragraph2 = (Paragraph)p1.ParentNode;
			if (paragraph.ParentNode == paragraph2.ParentNode)
			{
				this.f000b9f = paragraph;
				this.f001a23 = paragraph2;
				return;
			}
			if (paragraph.ParentNode.NodeType == NodeType.Cell && paragraph2.ParentNode.NodeType == NodeType.Cell && paragraph.ParentNode.ParentNode == paragraph2.ParentNode.ParentNode)
			{
				Cell cell = (Cell)paragraph.ParentNode;
				Node parentNode = cell.ParentNode;
				this.f000b9f = parentNode;
				this.f001a23 = parentNode;
				return;
			}
			throw new InvalidOperationException(string.Format(string.Intern("Mail merge region '{0}' is badly formed. TableStart and TableEnd should be in the same section, same table row or same table cell."), this.f00055e));
		}

		// Token: 0x06002EA7 RID: 11943 RVA: 0x0010E70C File Offset: 0x0010C90C
		private void m000f20()
		{
			if (this.f001737 != null)
			{
				this.f001737.Remove();
				this.f001a26.Remove();
			}
			CompositeNode parentNode = this.f000b9f.ParentNode;
			this.f001a21 = new c00056d(this.f000b9f.m000c30());
			parentNode.InsertBefore(this.f001a21, this.f000b9f);
			Node node = this.f000b9f;
			for (;;)
			{
				Node nextSibling = node.NextSibling;
				node.Remove();
				this.f001a22.Add(node);
				if (node == this.f001a23)
				{
					break;
				}
				node = nextSibling;
				if (node == null)
				{
					goto Block_3;
				}
			}
			return;
			Block_3:
			throw new InvalidOperationException(string.Intern("Unexpected end of children nodes reached."));
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x0010E7B0 File Offset: 0x0010C9B0
		private void m000f21()
		{
			while (this.f001a25.MoveNext())
			{
				this.f001624++;
				ArrayList p = this.m000f26();
				this.m000f22(p);
			}
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x0010E7E8 File Offset: 0x0010C9E8
		private void m000f22(ArrayList p0)
		{
			c0004db c0004db = c0004dc.m000ca9(p0);
			foreach (object obj in c0004db)
			{
				Field field = (Field)obj;
				FieldType fieldType = field.Start.FieldType;
				if (fieldType <= FieldType.FieldNext)
				{
					if (fieldType != FieldType.FieldIf)
					{
						if (fieldType != FieldType.FieldNext)
						{
							continue;
						}
						field.Remove();
						if (this.f001a25.MoveNext())
						{
							this.f001624++;
							continue;
						}
						break;
					}
				}
				else if (fieldType != FieldType.FieldMacroButton)
				{
					if (fieldType == FieldType.FieldMergeField)
					{
						this.m000f23(field as c0004cf);
						continue;
					}
					continue;
				}
				if (this.f001a24.UseNonMergeFields)
				{
					this.m000f23(field as c0004cf);
				}
			}
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x0010E8BC File Offset: 0x0010CABC
		private void m000f23(c0004cf p0)
		{
			if (string.Compare(p0.p0001e2, "Image", true) == 0)
			{
				this.m000f25(p0);
				return;
			}
			this.m000f24(p0);
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x0010E8E0 File Offset: 0x0010CAE0
		private void m000f24(c0004cf p0)
		{
			string fieldName = this.f001a24.m000c4f(p0.p00035e);
			object obj;
			bool value = this.f001a25.GetValue(fieldName, out obj);
			MergeFieldEventArgs mergeFieldEventArgs = new MergeFieldEventArgs(this.f001a24.m000873(), this.f001a25.TableName, this.f001624, p0, fieldName, p0.p00035e, obj);
			this.f001a24.m000c50(mergeFieldEventArgs);
			if (p0.End.ParentNode == null)
			{
				return;
			}
			string text;
			if (mergeFieldEventArgs.Text != null)
			{
				text = mergeFieldEventArgs.Text;
			}
			else
			{
				if (!value)
				{
					return;
				}
				if (obj != null && !Convert.IsDBNull(obj) && obj.ToString() != "")
				{
					if (c0001c3.m00064e(p0.p00035f))
					{
						text = c00007f.m000141(Convert.ToDouble(obj), p0.p00035f);
					}
					else if (c0001c3.m00064e(p0.p000360))
					{
						text = c00007f.m000140(Convert.ToDateTime(obj), p0.p000360);
					}
					else
					{
						text = obj.ToString();
					}
					text = c00007f.m00013f(text, p0.p000361);
					if (text.Length > 0)
					{
						text = string.Format("{0}{1}{2}", p0.p000362, text, p0.p000363);
					}
				}
				else
				{
					text = "";
				}
			}
			if (text.Length > 0)
			{
				this.f001a27.MoveToField(p0, true);
				p0.Remove();
				this.f001a27.Write(text);
				return;
			}
			Paragraph parentParagraph = p0.Start.ParentParagraph;
			p0.Remove();
			if (this.f001a24.RemoveEmptyParagraphs && !parentParagraph.p000651)
			{
				parentParagraph.Remove();
			}
		}

		// Token: 0x06002EAC RID: 11948 RVA: 0x0010EA7C File Offset: 0x0010CC7C
		private void m000f25(c0004cf p0)
		{
			string text = this.f001a24.m000c4f(p0.p00035e);
			object obj;
			bool value = this.f001a25.GetValue(text, out obj);
			MergeImageFieldEventArgs mergeImageFieldEventArgs = new MergeImageFieldEventArgs(this.f001a24.m000873(), this.f001a25.TableName, this.f001624, p0, text, p0.p00035e, obj);
			this.f001a24.m000c51(mergeImageFieldEventArgs);
			if (p0.End.ParentNode == null)
			{
				return;
			}
			Stream stream = null;
			if (c0001c3.m00064e(mergeImageFieldEventArgs.ImageFileName))
			{
				stream = c0001c4.m000676(mergeImageFieldEventArgs.ImageFileName);
			}
			else if (mergeImageFieldEventArgs.ImageStream != null)
			{
				stream = mergeImageFieldEventArgs.ImageStream;
			}
			else if (mergeImageFieldEventArgs.Image != null)
			{
				stream = new MemoryStream();
				c0002a0.m000883(mergeImageFieldEventArgs.Image, stream);
			}
			else
			{
				if (!value)
				{
					return;
				}
				if (obj != null && !Convert.IsDBNull(obj))
				{
					try
					{
						if (obj is byte[])
						{
							stream = new MemoryStream((byte[])obj);
						}
						else
						{
							if (!(obj is string))
							{
								throw new InvalidOperationException(string.Format(string.Intern("The data field {0} is expected to be byte[] or string, but it was {1}."), text, obj.GetType().ToString()));
							}
							stream = c0001c4.m000676(obj.ToString());
						}
					}
					catch (Exception ex)
					{
						throw new InvalidOperationException(string.Format(string.Intern("Cannot load image from field '{0}'. The field contains data in unsupported format. {1}"), text, ex.Message));
					}
				}
			}
			this.f001a27.MoveToField(p0, true);
			p0.Remove();
			if (stream != null)
			{
				this.f001a27.InsertImage(stream);
				stream.Close();
			}
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x0010EC0C File Offset: 0x0010CE0C
		private ArrayList m000f26()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.f001a22)
			{
				Node node = (Node)obj;
				Node node2 = node.Clone(true);
				this.f001a21.ParentNode.InsertBefore(node2, this.f001a21);
				arrayList.Add(node2);
			}
			return arrayList;
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x0010EC90 File Offset: 0x0010CE90
		private void m000071()
		{
			this.f001a21.Remove();
		}

		// Token: 0x04002530 RID: 9520
		private string f00055e;

		// Token: 0x04002531 RID: 9521
		private c00056d f001a21;

		// Token: 0x04002532 RID: 9522
		private ArrayList f001a22 = new ArrayList();

		// Token: 0x04002533 RID: 9523
		private Node f000b9f;

		// Token: 0x04002534 RID: 9524
		private Node f001a23;

		// Token: 0x04002535 RID: 9525
		private MailMerge f001a24;

		// Token: 0x04002536 RID: 9526
		private IMailMergeDataSource f001a25;

		// Token: 0x04002537 RID: 9527
		private int f001624;

		// Token: 0x04002538 RID: 9528
		private Field f001737;

		// Token: 0x04002539 RID: 9529
		private Field f001a26;

		// Token: 0x0400253A RID: 9530
		private DocumentBuilder f001a27;
	}
}
