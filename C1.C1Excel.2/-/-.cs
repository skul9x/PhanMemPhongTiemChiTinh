using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using C1.C1Excel;
using \u0080\u0083\u0002;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200003C RID: 60
	internal class \u0088\u008F\u0004
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x000127C8 File Offset: 0x0000EFC8
		internal \u0088\u008F\u0004(\u008A\u008F\u0004 opaqueTable, object owner)
		{
			this.\u0001 = opaqueTable;
			this.\u0002 = owner;
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002AA RID: 682 RVA: 0x000127E0 File Offset: 0x0000EFE0
		internal C1XLBook Book
		{
			get
			{
				if (this.\u0002 is C1XLBook)
				{
					return (C1XLBook)this.\u0002;
				}
				if (this.\u0002 is XLSheet)
				{
					return ((XLSheet)this.\u0002).Book;
				}
				return null;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0001281C File Offset: 0x0000F01C
		internal XLSheet Sheet
		{
			get
			{
				if (this.\u0002 is XLSheet)
				{
					return (XLSheet)this.\u0002;
				}
				return null;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00012838 File Offset: 0x0000F038
		internal XLShape Shape
		{
			get
			{
				return this.\u0003;
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00012840 File Offset: 0x0000F040
		internal void \u0002\u001B()
		{
			if (this.\u0001 == null)
			{
				return;
			}
			if (this.\u0002 is C1XLBook)
			{
				int num = 0;
				int num2 = 0;
				bool flag = false;
				foreach (object obj in ((IEnumerable)((C1XLBook)this.\u0002).Sheets))
				{
					XLSheet xlsheet = (XLSheet)obj;
					if (xlsheet.\u001A != null)
					{
						foreach (\u008B\u008F\u0004 u008B_u008F_u in xlsheet.\u001A)
						{
							if (u008B_u008F_u.\u0001 == \u0007\u008F\u0004.\u0014\u0002)
							{
								num2++;
							}
						}
					}
					if (xlsheet.HasDrawingEx)
					{
						flag = true;
					}
					num += xlsheet.Shapes.Count;
				}
				if (num == 0 && num2 > 0)
				{
					foreach (\u008B\u008F\u0004 u008B_u008F_u2 in this.\u0001)
					{
						if (u008B_u008F_u2.\u0001 == \u0007\u008F\u0004.\u0013\u0002)
						{
							num2 = 0;
						}
					}
				}
				if (num > 0 || num2 > 0)
				{
					foreach (\u008B\u008F\u0004 u008B_u008F_u3 in this.\u0001)
					{
						if (u008B_u008F_u3.\u0001 == \u0007\u008F\u0004.\u0013\u0002)
						{
							this.\u0001.Remove(u008B_u008F_u3);
							break;
						}
					}
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
						{
							this.\u009D\u009A\u0004(binaryWriter, false);
							this.\u0001.Add(\u0007\u008F\u0004.\u0013\u0002, memoryStream.ToArray(), null);
						}
					}
				}
				if (!flag)
				{
					return;
				}
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					using (BinaryWriter binaryWriter2 = new BinaryWriter(memoryStream2))
					{
						binaryWriter2.Write(2150);
						binaryWriter2.Write(0);
						binaryWriter2.Write(0);
						binaryWriter2.Write(0);
						binaryWriter2.Write(2);
						this.\u009D\u009A\u0004(binaryWriter2, true);
						this.\u0001.Add(\u0007\u008F\u0004.\u0016\u0002, memoryStream2.ToArray(), \u0007\u008F\u0004.\u0013\u0002);
					}
					return;
				}
			}
			if (this.\u0002 is XLSheet)
			{
				int num3 = 1;
				XLSheet xlsheet2 = (XLSheet)this.\u0002;
				List<XLShape> list = new List<XLShape>();
				for (int i = 0; i < xlsheet2.Shapes.Count; i++)
				{
					list.Add(xlsheet2.Shapes[i]);
				}
				if (xlsheet2.HasDrawingEx)
				{
					int num4 = 0;
					SortedList sortedList = new SortedList();
					ArrayList arrayList = new ArrayList();
					XLPrintSettings printSettings = xlsheet2.PrintSettings;
					if (printSettings != null)
					{
						if (printSettings.HeaderPictureLeft is XLPictureShape && ((XLPictureShape)printSettings.HeaderPictureLeft).Image != null)
						{
							arrayList.Add(printSettings.HeaderPictureLeft);
						}
						if (printSettings.HeaderPictureCenter is XLPictureShape && ((XLPictureShape)printSettings.HeaderPictureCenter).Image != null)
						{
							arrayList.Add(printSettings.HeaderPictureCenter);
						}
						if (printSettings.HeaderPictureRight is XLPictureShape && ((XLPictureShape)printSettings.HeaderPictureRight).Image != null)
						{
							arrayList.Add(printSettings.HeaderPictureRight);
						}
						if (printSettings.FooterPictureLeft is XLPictureShape && ((XLPictureShape)printSettings.FooterPictureLeft).Image != null)
						{
							arrayList.Add(printSettings.FooterPictureLeft);
						}
						if (printSettings.FooterPictureCenter is XLPictureShape && ((XLPictureShape)printSettings.FooterPictureCenter).Image != null)
						{
							arrayList.Add(printSettings.FooterPictureCenter);
						}
						if (printSettings.FooterPictureRight is XLPictureShape && ((XLPictureShape)printSettings.FooterPictureRight).Image != null)
						{
							arrayList.Add(printSettings.FooterPictureRight);
						}
					}
					using (MemoryStream memoryStream3 = new MemoryStream())
					{
						using (BinaryWriter binaryWriter3 = new BinaryWriter(memoryStream3))
						{
							binaryWriter3.Write(2150);
							binaryWriter3.Write(0);
							binaryWriter3.Write(0);
							binaryWriter3.Write(0);
							binaryWriter3.Write(1);
							ArrayList arrayList2 = new ArrayList();
							for (int j = 0; j < arrayList.Count; j++)
							{
								this.\u0003 = (XLShape)arrayList[j];
								this.\u0003.\u0002 = num3 + j;
								this.\u009E\u009A\u0004(binaryWriter3, arrayList2, j == 0, true);
							}
							sortedList.Add(this.\u0001.\u0091\u0088\u0002(null), arrayList2);
							num4 += (int)memoryStream3.Length;
							this.\u0001.Add(\u0007\u008F\u0004.\u0016\u0002, memoryStream3.ToArray(), null);
						}
					}
					this.\u009B\u009A\u0004(sortedList, num4);
				}
				if (list.Count > 0)
				{
					int num5 = 0;
					SortedList sortedList2 = new SortedList();
					for (int k = 0; k < list.Count; k++)
					{
						this.\u0003 = list[k];
						if (this.\u0003.Id == -1)
						{
							this.\u0004++;
							this.\u0003.\u0002 = this.\u0004;
						}
						using (MemoryStream memoryStream4 = new MemoryStream())
						{
							using (BinaryWriter binaryWriter4 = new BinaryWriter(memoryStream4))
							{
								ArrayList arrayList3 = new ArrayList();
								this.\u009E\u009A\u0004(binaryWriter4, arrayList3, k == 0, false);
								sortedList2.Add(this.\u0001.\u0091\u0088\u0002(this.\u0003.LinkRecord), arrayList3);
								num5 += (int)memoryStream4.Length;
								this.\u0001.Add(\u0007\u008F\u0004.\u0014\u0002, memoryStream4.ToArray(), this.\u0003.LinkRecord);
							}
						}
						using (MemoryStream memoryStream5 = new MemoryStream())
						{
							using (BinaryWriter binaryWriter5 = new BinaryWriter(memoryStream5))
							{
								this.\u009C\u009A\u0004(binaryWriter5);
								this.\u0001.Add(\u0007\u008F\u0004.\u0018\u0002, memoryStream5.ToArray(), this.\u0003.LinkRecord);
							}
						}
						if (this.\u0003.IsClientTextbox)
						{
							using (MemoryStream memoryStream6 = new MemoryStream())
							{
								using (BinaryWriter binaryWriter6 = new BinaryWriter(memoryStream6))
								{
									binaryWriter6.Write(0);
									binaryWriter6.Write(61453);
									binaryWriter6.Write(0);
									num5 += (int)memoryStream6.Length;
									this.\u0001.Add(\u0007\u008F\u0004.\u0014\u0002, memoryStream6.ToArray(), this.\u0003.LinkRecord);
								}
							}
						}
					}
					this.\u009B\u009A\u0004(sortedList2, num5);
				}
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00012FC4 File Offset: 0x0000F7C4
		private void \u009B\u009A\u0004(SortedList dic, int length)
		{
			foreach (object obj in dic.Keys)
			{
				int num = (int)obj;
				ArrayList arrayList = (ArrayList)dic[num];
				\u008B\u008F\u0004 u008B_u008F_u = this.\u0001[num];
				using (MemoryStream memoryStream = new MemoryStream(u008B_u008F_u.\u0002))
				{
					using (BinaryReader binaryReader = new BinaryReader(memoryStream))
					{
						using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
						{
							foreach (object obj2 in arrayList)
							{
								int num2 = (int)obj2;
								binaryReader.BaseStream.Position = (long)num2;
								int num3 = binaryReader.ReadInt32();
								binaryWriter.BaseStream.Position = (long)num2;
								if (num3 == -1)
								{
									binaryWriter.Write((int)memoryStream.Length - num2 - 4);
								}
								else if (num3 == -2)
								{
									binaryWriter.Write((int)memoryStream.Length - num2 + 4);
								}
								else
								{
									binaryWriter.Write(length - num2 - 4 + num3);
								}
							}
							length -= (int)memoryStream.Length;
						}
					}
				}
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x000131A4 File Offset: 0x0000F9A4
		internal void \u009C\u009A\u0004(BinaryWriter bw)
		{
			bw.Write(21);
			bw.Write(18);
			\u0018\u008F\u0004 u0018_u008F_u = this.\u0003.ShapeType;
			switch (u0018_u008F_u)
			{
			case \u0018\u008F\u0004.\u0002:
			case \u0018\u008F\u0004.\u0003:
				break;
			default:
				if (u0018_u008F_u == \u0018\u008F\u0004.\u0017\u0002)
				{
					bw.Write(8);
					goto IL_6F;
				}
				if (u0018_u008F_u != \u0018\u008F\u0004.\u0081\u0004)
				{
					bw.Write(30);
					goto IL_6F;
				}
				break;
			}
			if (this.\u0003.AnchorType == \u0017\u008F\u0004.\u0003)
			{
				bw.Write(25);
			}
			else
			{
				bw.Write(6);
			}
			IL_6F:
			bw.Write((ushort)this.\u0003.Id);
			bw.Write((ushort)this.\u0003.ObjectOptionFlags);
			long num = this.\u0003.ObjectOptionExFlags;
			bw.Write((int)(num >> 32));
			bw.Write((int)(num & (long)((ulong)-1)));
			bw.Write(0);
			if (this.\u0003 is XLPictureShape)
			{
				bw.Write(7);
				bw.Write(2);
				bw.Write(ushort.MaxValue);
				bw.Write(8);
				bw.Write(2);
				bw.Write((ushort)(1 + this.Book.\u001C.IndexOf(((XLPictureShape)this.\u0003).Image)));
			}
			else if (this.\u0003 is XLOpaqueShape)
			{
				Hashtable hashtable = ((XLOpaqueShape)this.\u0003).SubTypes;
				foreach (object obj in hashtable.Keys)
				{
					\u0019\u008F\u0004 u0019_u008F_u = (\u0019\u008F\u0004)obj;
					byte[] array = (byte[])hashtable[u0019_u008F_u];
					bw.Write((ushort)u0019_u008F_u);
					bw.Write((ushort)array.Length);
					bw.Write(array);
				}
			}
			bw.Write(0);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0001336C File Offset: 0x0000FB6C
		private void \u009D\u009A\u0004(BinaryWriter bw, bool extended)
		{
			int num = extended ? 1 : 0;
			int num2 = 0;
			ArrayList arrayList = new ArrayList();
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			ArrayList arrayList2 = new ArrayList();
			foreach (object obj in ((IEnumerable)this.Book.Sheets))
			{
				XLSheet xlsheet = (XLSheet)obj;
				hashtable[num2] = 0;
				if (extended)
				{
					goto IL_1D3;
				}
				foreach (object obj2 in ((IEnumerable)xlsheet.Shapes))
				{
					XLShape xlshape = (XLShape)obj2;
					this.\u0004 = Math.Max(xlshape.Id, this.\u0004);
					XLPictureShape xlpictureShape = xlshape as XLPictureShape;
					if (xlpictureShape != null && xlpictureShape.Image != null)
					{
						if (hashtable2.ContainsKey(xlpictureShape.Image))
						{
							hashtable2[xlpictureShape.Image] = 1 + (int)hashtable2[xlpictureShape.Image];
						}
						else
						{
							arrayList2.Add(xlpictureShape.Image);
							hashtable2.Add(xlpictureShape.Image, 1);
						}
					}
					hashtable[num2] = 1 + (int)hashtable[num2];
					num++;
				}
				if (xlsheet.\u001A != null)
				{
					using (IEnumerator<\u008B\u008F\u0004> enumerator3 = xlsheet.\u001A.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							\u008B\u008F\u0004 u008B_u008F_u = enumerator3.Current;
							if (u008B_u008F_u.\u0001 == \u0007\u008F\u0004.\u0014\u0002)
							{
								hashtable[num2] = 1 + (int)hashtable[num2];
								num++;
							}
						}
						goto IL_500;
					}
					goto IL_1D3;
				}
				IL_500:
				if ((int)hashtable[num2] > 0)
				{
					num2++;
					continue;
				}
				continue;
				IL_1D3:
				XLPrintSettings printSettings = xlsheet.PrintSettings;
				if (printSettings != null)
				{
					ArrayList arrayList3 = new ArrayList();
					if (printSettings.HeaderPictureLeft is XLPictureShape && ((XLPictureShape)printSettings.HeaderPictureLeft).Image != null)
					{
						arrayList3.Add(((XLPictureShape)printSettings.HeaderPictureLeft).Image);
						this.\u0004 = Math.Max(Math.Max(((XLPictureShape)printSettings.HeaderPictureLeft).Id, arrayList3.Count), this.\u0004);
					}
					if (printSettings.HeaderPictureCenter is XLPictureShape && ((XLPictureShape)printSettings.HeaderPictureCenter).Image != null)
					{
						arrayList3.Add(((XLPictureShape)printSettings.HeaderPictureCenter).Image);
						this.\u0004 = Math.Max(Math.Max(((XLPictureShape)printSettings.HeaderPictureCenter).Id, arrayList3.Count), this.\u0004);
					}
					if (printSettings.HeaderPictureRight is XLPictureShape && ((XLPictureShape)printSettings.HeaderPictureRight).Image != null)
					{
						arrayList3.Add(((XLPictureShape)printSettings.HeaderPictureRight).Image);
						this.\u0004 = Math.Max(Math.Max(((XLPictureShape)printSettings.HeaderPictureRight).Id, arrayList3.Count), this.\u0004);
					}
					if (printSettings.FooterPictureLeft is XLPictureShape && ((XLPictureShape)printSettings.FooterPictureLeft).Image != null)
					{
						arrayList3.Add(((XLPictureShape)printSettings.FooterPictureLeft).Image);
						this.\u0004 = Math.Max(Math.Max(((XLPictureShape)printSettings.FooterPictureLeft).Id, arrayList3.Count), this.\u0004);
					}
					if (printSettings.FooterPictureCenter is XLPictureShape && ((XLPictureShape)printSettings.FooterPictureCenter).Image != null)
					{
						arrayList3.Add(((XLPictureShape)printSettings.FooterPictureCenter).Image);
						this.\u0004 = Math.Max(Math.Max(((XLPictureShape)printSettings.FooterPictureCenter).Id, arrayList3.Count), this.\u0004);
					}
					if (printSettings.FooterPictureRight is XLPictureShape && ((XLPictureShape)printSettings.FooterPictureRight).Image != null)
					{
						arrayList3.Add(((XLPictureShape)printSettings.FooterPictureRight).Image);
						this.\u0004 = Math.Max(Math.Max(((XLPictureShape)printSettings.FooterPictureRight).Id, arrayList3.Count), this.\u0004);
					}
					foreach (object obj3 in arrayList3)
					{
						Image image = (Image)obj3;
						if (hashtable2.ContainsKey(image))
						{
							hashtable2[image] = 1 + (int)hashtable2[image];
						}
						else
						{
							arrayList2.Add(image);
							hashtable2.Add(image, 1);
						}
						hashtable[num2] = 1 + (int)hashtable[num2];
					}
					goto IL_500;
				}
				goto IL_500;
			}
			bw.Write(15);
			bw.Write(61440);
			arrayList.Add((int)bw.BaseStream.Position);
			bw.Write(50);
			bw.Write(0);
			bw.Write(61446);
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					binaryWriter.Write(Math.Max(this.\u0004, num));
					binaryWriter.Write(1 + num2);
					binaryWriter.Write(num + num2);
					binaryWriter.Write(num2);
					for (int i = 0; i < num2; i++)
					{
						binaryWriter.Write(1 + i);
						binaryWriter.Write(1 + (int)hashtable[i]);
					}
					bw.Write((int)memoryStream.Length);
					bw.Write(memoryStream.ToArray());
				}
			}
			if (arrayList2.Count > 0)
			{
				bw.Write((ushort)(arrayList2.Count << 4 | 15));
				bw.Write(61441);
				arrayList.Add((int)bw.BaseStream.Position);
				bw.Write(extended ? 26 : 0);
				foreach (object obj4 in arrayList2)
				{
					Image image2 = (Image)obj4;
					int num3 = (int)bw.BaseStream.Position;
					ImageFormat imageFormat = \u0089\u008F\u0004.\u000E\u009B\u0004(\u0088\u008F\u0004.\u0003\u009B\u0004(image2.RawFormat));
					byte[] array = \u0088\u008F\u0004.\u0006\u009B\u0004(image2, imageFormat);
					int num4 = array.Length;
					int num5 = array.Length;
					if (imageFormat == ImageFormat.Emf || imageFormat == ImageFormat.Wmf)
					{
						using (MemoryStream memoryStream2 = new MemoryStream())
						{
							using (new \u0089\u0083\u0002(memoryStream2))
							{
								num4 = array.Length + 33;
							}
						}
					}
					bw.Write((ushort)((int)\u0088\u008F\u0004.\u0003\u009B\u0004(imageFormat) << 4 | 2));
					bw.Write(61447);
					arrayList.Add((int)bw.BaseStream.Position);
					bw.Write(-num4 - num3);
					bw.Write(\u0088\u008F\u0004.\u0003\u009B\u0004(imageFormat));
					bw.Write(\u0088\u008F\u0004.\u0003\u009B\u0004(imageFormat));
					Guid guid = Guid.NewGuid();
					bw.Write(guid.ToByteArray());
					bw.Write(255);
					arrayList.Add((int)bw.BaseStream.Position);
					bw.Write(-num4 - num3 + 12);
					bw.Write((int)hashtable2[image2]);
					bw.Write(0);
					bw.Write(0);
					bw.Write(0);
					byte b = 0;
					if (imageFormat != ImageFormat.Emf && imageFormat != ImageFormat.Wmf)
					{
						b |= 2;
					}
					if ((int)hashtable2[image2] > 1)
					{
						b |= 4;
					}
					bw.Write(b);
					bw.Write(0);
					bw.Write(\u0088\u008F\u0004.\u0002\u009B\u0004(\u0088\u008F\u0004.\u0003\u009B\u0004(imageFormat)));
					bw.Write((ushort)(61464 | (int)\u0088\u008F\u0004.\u0003\u009B\u0004(imageFormat)));
					if (imageFormat == ImageFormat.Emf || imageFormat == ImageFormat.Wmf)
					{
						bw.Write(array.Length + 50);
						bw.Write(guid.ToByteArray());
						bw.Write(num5);
						bw.Write(0);
						bw.Write(0);
						bw.Write(240);
						bw.Write(180);
						bw.Write(2784240);
						bw.Write(2109240);
						bw.Write(array.Length);
						if (num5 == array.Length)
						{
							bw.Write(254);
						}
						else
						{
							bw.Write(0);
						}
						bw.Write(254);
						bw.Write(array);
					}
					else
					{
						bw.Write(array.Length + 17);
						bw.Write(guid.ToByteArray());
						bw.Write(byte.MaxValue);
						bw.Write(array);
					}
				}
			}
			if (!extended)
			{
				bw.Write(51);
				bw.Write(61451);
				bw.Write(18);
				bw.Write(191);
				bw.Write(524296);
				bw.Write(385);
				bw.Write(134217793);
				bw.Write(448);
				bw.Write(134217792);
			}
			bw.Write(64);
			bw.Write(61726);
			bw.Write(16);
			if (extended)
			{
				bw.Write(65535);
				bw.Write(0);
				bw.Write(8421504);
			}
			else
			{
				bw.Write(134217741);
				bw.Write(134217740);
				bw.Write(134217751);
			}
			bw.Write(268435703);
			if (extended)
			{
				this.Book.\u001D = arrayList2;
			}
			else
			{
				this.Book.\u001C = arrayList2;
			}
			int num6 = (int)bw.BaseStream.Length;
			foreach (object obj5 in arrayList)
			{
				int num7 = (int)obj5;
				int num8 = new BinaryReader(bw.BaseStream)
				{
					BaseStream = 
					{
						Position = (long)num7
					}
				}.ReadInt32();
				bw.BaseStream.Position = (long)num7;
				bw.Write((num8 < 0) ? (-num8 - num7 + 65) : (num6 - num7 - 54 + num8));
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00013F38 File Offset: 0x00010738
		private void \u009E\u009A\u0004(BinaryWriter bw, ArrayList positions, bool first, bool extended)
		{
			XLSheet xlsheet = this.\u0002 as XLSheet;
			int num = extended ? xlsheet.DrawingExCount : xlsheet.Shapes.Count;
			int count = this.Book.Sheets.Count;
			int num2 = this.Book.Sheets.IndexOf(xlsheet);
			int value = extended ? (1024 + count) : (1024 * (count - num2) + num);
			int num3 = 0;
			byte[] array = null;
			SortedList sortedList = new SortedList();
			if (this.\u0003 != null)
			{
				if (extended)
				{
					ArrayList u001C = this.Book.\u001C;
					this.Book.\u001C = this.Book.\u001D;
					this.\u0003.CreateProperties(sortedList);
					this.Book.\u001C = u001C;
					if (!sortedList.ContainsKey(127))
					{
						sortedList.Add(127, 16777472);
					}
				}
				else
				{
					this.\u0003.CreateProperties(sortedList);
				}
				if (this.\u0003.LineWidth > 0f && !(this.\u0003 is XLOpaqueShape))
				{
					sortedList.Add(511, (this.\u0003.LineWidth > 0f) ? 1572888 : 1572880);
				}
				if (this.\u0003 is XLPictureShape)
				{
					int num4 = 2 * (1 + ((XLPictureShape)this.\u0003).FileName.Length);
					sortedList.Add(261, num4);
					num3 += num4;
				}
				if (this.\u0003.Name != string.Empty)
				{
					int num5 = 2 * (1 + this.\u0003.Name.Length);
					sortedList.Add(896, num5);
					num3 += num5;
				}
				if (!extended && this.\u0003.Description != string.Empty)
				{
					int num6 = 2 * (1 + this.\u0003.Description.Length);
					sortedList.Add(897, num6);
					num3 += num6;
				}
				if (this.\u0003.Hyperlink != string.Empty)
				{
					array = \u0080\u008F\u0004.\u0081\u009A\u0004(this.\u0003.Hyperlink);
					num3 += array.Length;
					ushort num7 = 898;
					sortedList.Add(num7, array.Length);
					if (!sortedList.ContainsKey(959))
					{
						sortedList.Add(959, 524296);
					}
				}
			}
			if (first)
			{
				bw.Write(15);
				bw.Write(61442);
				positions.Add((int)bw.BaseStream.Position);
				bw.Write(0);
				if (extended)
				{
					bw.Write(16);
				}
				else
				{
					bw.Write((ushort)(16 * ((count > num2 + 1) ? (num2 + 2) : 1)));
				}
				bw.Write(61448);
				bw.Write(8);
				bw.Write(1 + num);
				bw.Write(value);
				bw.Write(15);
				bw.Write(61443);
				positions.Add((int)bw.BaseStream.Position);
				bw.Write(0);
			}
			bw.Write(15);
			bw.Write(61444);
			if (first)
			{
				if (extended)
				{
					bw.Write((int)bw.BaseStream.Position - 10);
				}
				else
				{
					bw.Write((int)bw.BaseStream.Position + 4);
				}
			}
			else if (extended)
			{
				bw.Write(40 + num3 + sortedList.Count * 6);
			}
			else
			{
				positions.Add((int)bw.BaseStream.Position);
				bw.Write((this.\u0003 != null && this.\u0003.IsClientTextbox) ? -2 : -1);
			}
			if (first)
			{
				bw.Write(1);
				bw.Write(61449);
				bw.Write(16);
				for (int i = 0; i < 16; i++)
				{
					bw.Write(0);
				}
				bw.Write(2);
				bw.Write(61450);
				bw.Write(8);
				bw.Write(1024);
				bw.Write(327680);
				bw.Write(0);
				if (this.\u0003 != null)
				{
					bw.Write(15);
					bw.Write(61444);
					if (extended)
					{
						bw.Write(40 + num3 + sortedList.Count * 6);
					}
					else
					{
						positions.Add((int)bw.BaseStream.Position);
						bw.Write(this.\u0003.IsClientTextbox ? -2 : -1);
					}
				}
			}
			if (this.\u0003 == null)
			{
				return;
			}
			bw.Write((ushort)((int)this.\u0003.ShapeType << 4 | \u0018\u008F\u0004.\u0003));
			bw.Write(61450);
			bw.Write(8);
			bw.Write((ushort)(1024 | this.\u0003.Id));
			bw.Write(167772160);
			bw.Write(0);
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					foreach (object obj in sortedList.Keys)
					{
						ushort num8 = (ushort)obj;
						ushort num9 = num8;
						switch (num9)
						{
						case 260:
							binaryWriter.Write(num8 | 16384);
							break;
						case 261:
							goto IL_596;
						default:
							switch (num9)
							{
							case 896:
							case 897:
							case 898:
								goto IL_596;
							default:
								binaryWriter.Write(num8);
								break;
							}
							break;
						}
						IL_5B1:
						binaryWriter.Write((int)sortedList[num8]);
						continue;
						IL_596:
						binaryWriter.Write(num8 | 49152);
						goto IL_5B1;
					}
					if (this.\u0003 is XLPictureShape)
					{
						binaryWriter.Write(Encoding.Unicode.GetBytes(((XLPictureShape)this.\u0003).FileName));
						binaryWriter.Write(0);
					}
					if (this.\u0003.Name != string.Empty)
					{
						binaryWriter.Write(Encoding.Unicode.GetBytes(this.\u0003.Name));
						binaryWriter.Write(0);
					}
					if (this.\u0003.Description != string.Empty)
					{
						binaryWriter.Write(Encoding.Unicode.GetBytes(this.\u0003.Description));
						binaryWriter.Write(0);
					}
					if (array != null && array.Length > 0)
					{
						binaryWriter.Write(array);
					}
					int num10 = (int)memoryStream.Length;
					bw.Write((ushort)((num10 - num3) / 6 << 4 | 3));
					bw.Write(61451);
					bw.Write(num10);
					bw.Write(memoryStream.ToArray());
				}
			}
			bw.Write(0);
			bw.Write(61456);
			if (extended)
			{
				Rectangle rectangle = this.\u0003.Rectangle;
				bw.Write(8);
				bw.Write(C1XLBook.TwipsToPixels((double)rectangle.Width));
				bw.Write(C1XLBook.TwipsToPixels((double)rectangle.Height));
			}
			else
			{
				int val = (xlsheet.Book != null) ? (xlsheet.Book.MaxRows - 1) : 32767;
				int val2 = (xlsheet.Book != null) ? (xlsheet.Book.MaxColumns - 1) : 32767;
				int num11 = xlsheet.\u0016\u0092\u0003(this.\u0003.Column);
				int num12 = xlsheet.\u0008\u0092\u0003(this.\u0003.Row);
				int num13 = this.\u0003.EndPoint.X + num11;
				int num14 = this.\u0003.EndPoint.Y + num12;
				ushort num15 = (ushort)Math.Min(xlsheet.\u009A\u009D\u0004(0, this.\u0003.StartPoint.X + num11, out num11), val2);
				ushort num16 = (ushort)Math.Min(xlsheet.\u0099\u009D\u0004(0, this.\u0003.StartPoint.Y + num12, out num12), val);
				ushort value2 = xlsheet.\u0099\u0096\u0015((int)num15, num11);
				ushort value3 = xlsheet.\u009A\u0096\u0015((int)num16, num12);
				num13 -= xlsheet.\u0016\u0092\u0003((int)num15);
				num14 -= xlsheet.\u0008\u0092\u0003((int)num16);
				ushort num17 = (ushort)Math.Min(xlsheet.\u009A\u009D\u0004((int)num15, num13, out num11), val2);
				ushort num18 = (ushort)Math.Min(xlsheet.\u0099\u009D\u0004((int)num16, num14, out num12), val);
				ushort value4 = xlsheet.\u0099\u0096\u0015((int)num17, num11);
				ushort value5 = xlsheet.\u009A\u0096\u0015((int)num18, num12);
				bw.Write(18);
				bw.Write((short)this.\u0003.AnchorType);
				bw.Write(num15);
				bw.Write(value2);
				bw.Write(num16);
				bw.Write(value3);
				bw.Write(num17);
				bw.Write(value4);
				bw.Write(num18);
				bw.Write(value5);
			}
			if (!extended)
			{
				bw.Write(0);
				bw.Write(61457);
				bw.Write(0);
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000148C4 File Offset: 0x000110C4
		internal static ushort \u0002\u009B\u0004(byte blipType)
		{
			switch (blipType)
			{
			case 0:
				return 0;
			case 2:
				return 15680;
			case 3:
				return 8544;
			case 4:
				return 21536;
			case 5:
				return 18080;
			case 6:
				return 28160;
			case 7:
				return 31360;
			}
			throw new ArgumentException();
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00014928 File Offset: 0x00011128
		internal static byte \u0003\u009B\u0004(ImageFormat format)
		{
			if (format == ImageFormat.Emf)
			{
				return 2;
			}
			if (format == ImageFormat.Wmf)
			{
				return 2;
			}
			if (format == ImageFormat.Jpeg)
			{
				return 5;
			}
			if (format == ImageFormat.Png)
			{
				return 6;
			}
			if (format.Guid.Equals(ImageFormat.Emf.Guid))
			{
				return 2;
			}
			if (format.Guid.Equals(ImageFormat.Wmf.Guid))
			{
				return 2;
			}
			if (format.Guid.Equals(ImageFormat.Jpeg.Guid))
			{
				return 5;
			}
			if (format.Guid.Equals(ImageFormat.Png.Guid))
			{
				return 6;
			}
			return 6;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x000149D0 File Offset: 0x000111D0
		private static Metafile \u0004\u009B\u0004(Image img)
		{
			if (img is Metafile)
			{
				return (Metafile)img;
			}
			Metafile result;
			using (Bitmap bitmap = new Bitmap(1, 1))
			{
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					IntPtr hdc = graphics.GetHdc();
					try
					{
						RectangleF rectangleF = new RectangleF(0f, 0f, (float)img.Width, (float)img.Height);
						Metafile metafile = new Metafile(hdc, rectangleF, MetafileFrameUnit.Pixel, EmfType.EmfOnly);
						using (Graphics graphics2 = Graphics.FromImage(metafile))
						{
							graphics2.DrawImage(img, rectangleF);
						}
						result = metafile;
					}
					finally
					{
						graphics.ReleaseHdc(hdc);
					}
				}
			}
			return result;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00014AA4 File Offset: 0x000112A4
		internal static byte[] \u0005\u009B\u0004(Metafile mf)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (Bitmap bitmap = new Bitmap(1, 1))
				{
					using (Graphics graphics = Graphics.FromImage(bitmap))
					{
						IntPtr hdc = graphics.GetHdc();
						MetafileHeader metafileHeader = mf.GetMetafileHeader();
						Rectangle rectangle = (metafileHeader != null && !metafileHeader.Bounds.IsEmpty) ? metafileHeader.Bounds : new Rectangle(0, 0, mf.Width, mf.Height);
						RectangleF frameRect = new RectangleF(0f, 0f, (float)mf.Width, (float)mf.Height);
						Metafile image = new Metafile(memoryStream, hdc, frameRect, MetafileFrameUnit.Pixel, EmfType.EmfOnly);
						using (Graphics graphics2 = Graphics.FromImage(image))
						{
							graphics2.DrawImage(mf, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
						}
						graphics.ReleaseHdc(hdc);
						memoryStream.Flush();
					}
				}
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00014BE0 File Offset: 0x000113E0
		internal static byte[] \u0006\u009B\u0004(Image img)
		{
			return \u0088\u008F\u0004.\u0006\u009B\u0004(img, \u0089\u008F\u0004.\u000E\u009B\u0004(\u0088\u008F\u0004.\u0003\u009B\u0004(img.RawFormat)));
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00014BF8 File Offset: 0x000113F8
		internal static byte[] \u0006\u009B\u0004(Image img, ImageFormat imgf)
		{
			if (imgf == ImageFormat.Emf || imgf == ImageFormat.Wmf)
			{
				return \u0088\u008F\u0004.\u0005\u009B\u0004(img as Metafile);
			}
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				img.Save(memoryStream, imgf);
				byte[] array = memoryStream.ToArray();
				if (imgf == ImageFormat.Bmp)
				{
					byte[] array2 = new byte[array.Length - 14];
					Array.Copy(array, 14, array2, 0, array2.Length);
					array = array2;
				}
				result = array;
			}
			return result;
		}

		// Token: 0x040002D1 RID: 721
		private \u008A\u008F\u0004 \u0001;

		// Token: 0x040002D2 RID: 722
		private object \u0002;

		// Token: 0x040002D3 RID: 723
		private XLShape \u0003;

		// Token: 0x040002D4 RID: 724
		private int \u0004;
	}
}
