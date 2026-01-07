using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using C1.C1Excel;
using \u0080\u0083\u0002;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200003D RID: 61
	internal class \u0089\u008F\u0004
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x00014C78 File Offset: 0x00011478
		internal \u0089\u008F\u0004(\u008A\u008F\u0004 opaqueTable, object owner)
		{
			this.\u0001 = opaqueTable;
			this.\u0002 = new Hashtable();
			this.\u0003 = owner;
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00014C9C File Offset: 0x0001149C
		internal C1XLBook Book
		{
			get
			{
				if (this.\u0003 is C1XLBook)
				{
					return (C1XLBook)this.\u0003;
				}
				if (this.\u0003 is XLSheet)
				{
					return ((XLSheet)this.\u0003).Book;
				}
				return null;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00014CD8 File Offset: 0x000114D8
		internal XLSheet Sheet
		{
			get
			{
				if (this.\u0003 is XLSheet)
				{
					return (XLSheet)this.\u0003;
				}
				return null;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00014CF4 File Offset: 0x000114F4
		internal XLShape Shape
		{
			get
			{
				return this.\u0004;
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00014CFC File Offset: 0x000114FC
		internal void \u0013\u0006\u0004()
		{
			if (this.\u0001 == null || this.\u0001.Count == 0)
			{
				return;
			}
			bool flag = this.Book.\u001C.Count > 0;
			bool flag2 = true;
			while (this.\u0001.CurrentRecord != null)
			{
				\u008B\u008F\u0004 u008B_u008F_u = this.\u0001.CurrentRecord;
				using (MemoryStream memoryStream = new MemoryStream(u008B_u008F_u.\u0002))
				{
					\u009F\u008E\u0004 u009F_u008E_u = new \u009F\u008E\u0004(memoryStream, this.\u0001);
					\u0007\u008F\u0004 u0007_u008F_u = u009F_u008E_u.Code;
					if (u0007_u008F_u <= \u0007\u008F\u0004.\u0018\u0002)
					{
						if (u0007_u008F_u != \u0007\u008F\u0004.\u001A\u0002)
						{
							if (u0007_u008F_u != \u0007\u008F\u0004.\u0008)
							{
								if (u0007_u008F_u != \u0007\u008F\u0004.\u0018\u0002)
								{
									goto IL_34F;
								}
								if (flag && this.\u0007\u009B\u0004(u009F_u008E_u))
								{
									this.\u0001.\u0012\u009B\u0004();
									continue;
								}
								this.\u0001.\u0011\u009B\u0004();
								continue;
							}
						}
						else
						{
							bool flag3 = false;
							if (flag3)
							{
								this.\u0001.\u0012\u009B\u0004();
								continue;
							}
							this.\u0001.\u0011\u009B\u0004();
							continue;
						}
					}
					else if (u0007_u008F_u <= \u0007\u008F\u0004.\u0015\u0002)
					{
						if (u0007_u008F_u == \u0007\u008F\u0004.\u0017\u0002)
						{
							u009F_u008E_u.\u009F\u0097\u0004();
							u009F_u008E_u.\u009F\u0097\u0004();
							int count = u009F_u008E_u.\u0001\u0098\u0004();
							Image image = null;
							byte[] buffer = u009F_u008E_u.\u001D\u001E\u0004(count);
							using (MemoryStream memoryStream2 = new MemoryStream(buffer))
							{
								image = Image.FromStream(memoryStream2);
							}
							if (image != null)
							{
								this.Book.\u001C.Add(image);
								if (this.\u0004 is XLPictureShape)
								{
									((XLPictureShape)this.\u0004).\u0006 = image;
									if (!this.Sheet.Shapes.Contains(this.\u0004))
									{
										this.Sheet.Shapes.Add(this.\u0004);
									}
								}
							}
							this.\u0001.\u0011\u009B\u0004();
							continue;
						}
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u0013\u0002:
						case \u0007\u008F\u0004.\u0014\u0002:
							break;
						case \u0007\u008F\u0004.\u0015\u0002:
							this.\u0001.\u0012\u009B\u0004();
							continue;
						default:
							goto IL_34F;
						}
					}
					else if (u0007_u008F_u != \u0007\u008F\u0004.\u0019\u0002)
					{
						if (u0007_u008F_u != \u0007\u008F\u0004.\u0016\u0002)
						{
							goto IL_34F;
						}
					}
					else
					{
						if (flag)
						{
							this.\u0001.\u0012\u009B\u0004(this.\u0001.\u0002);
							continue;
						}
						this.\u0001.\u0011\u009B\u0004();
						continue;
					}
					if (u009F_u008E_u.Code == \u0007\u008F\u0004.\u0008)
					{
						if (!flag)
						{
							this.\u0001.\u0011\u009B\u0004();
							continue;
						}
						if (this.\u0001.PeekNextRecord != null && u008B_u008F_u.\u0002.Length >= 4)
						{
							byte[] u = u008B_u008F_u.\u0002;
							\u008B\u008F\u0004 u008B_u008F_u2 = this.\u0001.PeekNextRecord;
							uint num = (uint)(((int)u[3] << 24) + ((int)u[2] << 16) + ((int)u[1] << 8) + (int)u[0]);
							if ((u008B_u008F_u2.\u0001 != \u0007\u008F\u0004.\u0018\u0002 || num != 4026793999U) && (u008B_u008F_u2.\u0001 != \u0007\u008F\u0004.\u0019\u0002 || num != 4027383808U))
							{
								this.\u0001.\u0011\u009B\u0004();
								continue;
							}
						}
					}
					if (this.\u0008\u009B\u0004(u009F_u008E_u, u009F_u008E_u.Code == \u0007\u008F\u0004.\u0016\u0002))
					{
						this.\u0001.\u0012\u009B\u0004();
						flag2 = false;
						flag = true;
						continue;
					}
					if (flag)
					{
						this.\u0001.\u0012\u009B\u0004();
					}
					else
					{
						this.\u0001.\u0011\u009B\u0004();
					}
					u008B_u008F_u = this.\u0001.CurrentRecord;
					if (u008B_u008F_u == null || u008B_u008F_u.\u0001 != \u0007\u008F\u0004.\u0018\u0002)
					{
						continue;
					}
					if (flag)
					{
						this.\u0001.\u0012\u009B\u0004();
						continue;
					}
					this.\u0001.\u0011\u009B\u0004();
					continue;
					IL_34F:
					if (flag && u009F_u008E_u.Code == \u0007\u008F\u0004.\u0019\u0002)
					{
						this.\u0001.\u0012\u009B\u0004(this.\u0001.\u0002);
					}
					else
					{
						this.\u0001.\u0011\u009B\u0004();
						if (!flag2)
						{
							flag = false;
						}
					}
				}
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x000150E4 File Offset: 0x000118E4
		internal bool \u0007\u009B\u0004(\u009F\u008E\u0004 br)
		{
			bool flag = false;
			this.\u0002.Clear();
			bool result;
			try
			{
				for (;;)
				{
					\u0019\u008F\u0004 u0019_u008F_u = (\u0019\u008F\u0004)br.\u009F\u0097\u0004();
					int num = (int)br.\u009F\u0097\u0004();
					long position = br.Position;
					switch (u0019_u008F_u)
					{
					case \u0019\u008F\u0004.\u0001:
						goto IL_30E;
					case \u0019\u008F\u0004.\u0002:
					case \u0019\u008F\u0004.\u0004:
					case \u0019\u008F\u0004.\u0008:
					case \u0019\u008F\u0004.\u000E:
					case \u0019\u008F\u0004.\u000F:
					case \u0019\u008F\u0004.\u0010:
					case \u0019\u008F\u0004.\u0011:
					case \u0019\u008F\u0004.\u0012:
					case \u0019\u008F\u0004.\u0013:
					case \u0019\u008F\u0004.\u0014:
					case \u0019\u008F\u0004.\u0015:
					case \u0019\u008F\u0004.\u0017:
						this.\u0002.Add(u0019_u008F_u, br.\u001D\u001E\u0004(num));
						break;
					case \u0019\u008F\u0004.\u0003:
						if (num == 0)
						{
							goto Block_4;
						}
						this.\u0002.Add(u0019_u008F_u, br.\u001D\u001E\u0004(num));
						break;
					case \u0019\u008F\u0004.\u0016:
						goto IL_306;
					case \u0019\u008F\u0004.\u0018:
						br.\u009F\u0097\u0004();
						if (this.\u0004 != null)
						{
							this.\u0004.\u0002 = (int)br.\u009F\u0097\u0004();
							this.\u0004.ObjectOptionFlags = (\u001B\u008F\u0004)br.\u009F\u0097\u0004();
							this.\u0004.ObjectOptionExFlags = ((long)br.\u0001\u0098\u0004() << 32) + (long)br.\u0001\u0098\u0004();
							flag = true;
						}
						break;
					}
					br.Position = position + (long)num;
				}
				Block_4:
				\u001C\u008F\u0004 u001C_u008F_u = (\u001C\u008F\u0004)br.\u009F\u0097\u0004();
				br.\u009F\u0097\u0004();
				br.\u009F\u0097\u0004();
				short num2 = br.\u009F\u0097\u0004();
				short x = br.\u009F\u0097\u0004();
				short num3 = br.\u009F\u0097\u0004();
				short y = br.\u009F\u0097\u0004();
				short col = br.\u009F\u0097\u0004();
				short num4 = br.\u009F\u0097\u0004();
				short row = br.\u009F\u0097\u0004();
				short num5 = br.\u009F\u0097\u0004();
				br.\u009F\u0097\u0004();
				if (u001C_u008F_u == \u001C\u008F\u0004.\u000E)
				{
					XLSheet xlsheet = this.\u0003 as XLSheet;
					int count = this.Book.\u001C.Count;
					Image img = null;
					if (count > 0)
					{
						img = (Image)this.Book.\u001C[count - 1];
					}
					XLPictureShape xlpictureShape = this.\u0004 = new XLPictureShape(this.Sheet, img);
					this.\u0004.\u0002 = 1 + this.Sheet.Shapes.Count;
					this.Sheet.Shapes.Add(this.\u0004);
					this.\u0004.\u0004 = (int)num2;
					this.\u0004.\u0003 = (int)num3;
					this.\u0004.StartPoint = new Point((int)x, (int)y);
					int num6 = xlsheet.\u0016\u0092\u0003((int)col) - xlsheet.\u0016\u0092\u0003((int)num2);
					int num7 = xlsheet.\u0008\u0092\u0003((int)row) - xlsheet.\u0008\u0092\u0003((int)num3);
					num6 += (int)num4;
					num7 += (int)num5;
					this.\u0004.EndPoint = new Point(num6, num7);
					br.Position += 6L;
					XLStyle.\u009C\u009D\u0004((int)br.ReadByte());
					XLStyle.\u009C\u009D\u0004((int)br.ReadByte());
					br.ReadByte();
					br.ReadByte();
					xlpictureShape.LineColor = XLStyle.\u009C\u009D\u0004((int)br.ReadByte());
					xlpictureShape.DashedLineStyle = (XLShapeDashedLineStyleEnum)br.ReadByte();
					xlpictureShape.LineWidth = (float)br.ReadByte();
					br.ReadByte();
					br.\u009F\u0097\u0004();
					br.\u009F\u0097\u0004();
				}
				return true;
				IL_306:
				return false;
				IL_30E:
				result = flag;
			}
			finally
			{
				if (this.\u0002.Count > 0 && this.\u0004 is XLOpaqueShape && ((XLOpaqueShape)this.\u0004).SubTypes.Count == 0)
				{
					foreach (object obj in this.\u0002.Keys)
					{
						\u0019\u008F\u0004 u0019_u008F_u2 = (\u0019\u008F\u0004)obj;
						((XLOpaqueShape)this.\u0004).SubTypes.Add(u0019_u008F_u2, this.\u0002[u0019_u008F_u2]);
					}
					this.\u0002.Clear();
				}
			}
			return result;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00015500 File Offset: 0x00011D00
		private bool \u0008\u009B\u0004(\u009F\u008E\u0004 br, bool extended)
		{
			if (br.Size < 8)
			{
				return false;
			}
			int num = (int)br.Size;
			bool result = false;
			this.\u0004 = null;
			ImageFormat imageFormat = ImageFormat.Png;
			while (num > 0 && br.Position < (long)br.Size)
			{
				ushort num2 = br.\u0002\u0098\u0004();
				ushort num3 = br.\u0002\u0098\u0004();
				int num4 = br.\u0001\u0098\u0004();
				num -= 8;
				if (num3 >= 61464 && num3 <= 61719)
				{
					bool flag = false;
					br.\u001D\u001E\u0004(16);
					int num5 = num4 - 16;
					this.\u0001.CurrentRecord;
					if (imageFormat == ImageFormat.Emf || imageFormat == ImageFormat.Wmf)
					{
						br.\u0001\u0098\u0004();
						br.\u0001\u0098\u0004();
						br.\u0001\u0098\u0004();
						br.\u0001\u0098\u0004();
						br.\u0001\u0098\u0004();
						br.\u0001\u0098\u0004();
						br.\u0001\u0098\u0004();
						br.\u0001\u0098\u0004();
						byte b = br.ReadByte();
						br.ReadByte();
						if (b != 254)
						{
							flag = true;
						}
						num5 -= 34;
					}
					else
					{
						br.ReadByte();
						num5--;
					}
					MemoryStream memoryStream = new MemoryStream();
					byte[] array = br.\u001D\u001E\u0004(num5);
					if (imageFormat == ImageFormat.Bmp)
					{
						memoryStream.WriteByte(66);
						memoryStream.WriteByte(77);
						int num6 = num5 + 14;
						memoryStream.WriteByte((byte)(num6 & 255));
						memoryStream.WriteByte((byte)(num6 >> 8 & 255));
						memoryStream.WriteByte((byte)(num6 >> 16 & 255));
						memoryStream.WriteByte((byte)(num6 >> 24 & 255));
						memoryStream.WriteByte(0);
						memoryStream.WriteByte(0);
						memoryStream.WriteByte(0);
						memoryStream.WriteByte(0);
						int num7 = (int)array[0] + ((int)array[1] << 8) + ((int)array[2] << 16) + ((int)array[3] << 24);
						int num8 = (int)array[32] + ((int)array[33] << 8) + ((int)array[34] << 16) + ((int)array[35] << 24);
						int num9 = num7 + 4 * num8 + 14;
						memoryStream.WriteByte((byte)(num9 & 255));
						memoryStream.WriteByte((byte)(num9 >> 8 & 255));
						memoryStream.WriteByte((byte)(num9 >> 16 & 255));
						memoryStream.WriteByte((byte)(num9 >> 24 & 255));
					}
					memoryStream.Write(array, 0, array.Length);
					memoryStream.Position = 0L;
					Image image;
					if (imageFormat == ImageFormat.Emf || imageFormat == ImageFormat.Wmf)
					{
						if (flag)
						{
							\u0087\u0083\u0002 stream = new \u0087\u0083\u0002(memoryStream);
							image = Image.FromStream(stream);
						}
						else
						{
							image = Image.FromStream(memoryStream);
						}
					}
					else
					{
						image = Image.FromStream(memoryStream);
					}
					result = true;
					if (image != null)
					{
						if (extended)
						{
							int count = this.Book.\u001D.Count;
							if (count > 0 && this.Book.\u001D[count - 1] == null)
							{
								this.Book.\u001D[count - 1] = image;
							}
							else
							{
								this.Book.\u001D.Add(image);
							}
						}
						else
						{
							int num10 = 0;
							int num11 = this.Book.\u001C.Count;
							while (num11 > 0 && this.Book.\u001C[num11 - 1] == null)
							{
								this.Book.\u001C[num11 - 1] = image;
								num10++;
								num11--;
							}
							if (num10 == 0)
							{
								this.Book.\u001C.Add(image);
							}
							if (this.\u0004 is XLPictureShape && ((XLPictureShape)this.\u0004).Image == null)
							{
								((XLPictureShape)this.\u0004).\u0006 = image;
							}
						}
					}
				}
				else
				{
					if (num3 == 61447 && 36 <= num && 36 <= num4)
					{
						long position = br.Position;
						ImageFormat imageFormat2 = \u0089\u008F\u0004.\u000E\u009B\u0004(br.ReadByte());
						\u0089\u008F\u0004.\u000E\u009B\u0004(br.ReadByte());
						imageFormat = imageFormat2;
						br.\u001D\u001E\u0004(16);
						br.\u009F\u0097\u0004();
						br.\u0001\u0098\u0004();
						br.\u0001\u0098\u0004();
						br.\u0001\u0098\u0004();
						br.ReadByte();
						br.ReadByte();
						byte b2 = br.ReadByte();
						br.ReadByte();
						byte b3 = b2;
						if (b3 != 0)
						{
						}
						if (extended)
						{
							this.Book.\u001D.Add(null);
						}
						else
						{
							this.Book.\u001C.Add(null);
						}
						num -= (int)(br.Position - position);
						num4 = 0;
					}
					else if (num3 == 61456 && num >= num4 && 18 <= num4)
					{
						long position2 = br.Position;
						XLSheet xlsheet = this.\u0003 as XLSheet;
						short num12 = br.\u009F\u0097\u0004();
						this.\u0004.AnchorType = (\u0017\u008F\u0004)(num12 & 7);
						int num13 = (int)br.\u009F\u0097\u0004();
						int dx = (int)br.\u009F\u0097\u0004();
						int num14 = (int)br.\u009F\u0097\u0004();
						int dy = (int)br.\u009F\u0097\u0004();
						int col = (int)br.\u009F\u0097\u0004();
						int dx2 = (int)br.\u009F\u0097\u0004();
						int row = (int)br.\u009F\u0097\u0004();
						int dy2 = (int)br.\u009F\u0097\u0004();
						if (this.\u0004 != null)
						{
							this.\u0004.\u0004 = num13;
							this.\u0004.\u0003 = num14;
							int num15 = (int)xlsheet.\u0097\u0096\u0015(num13, dx);
							int num16 = (int)xlsheet.\u0098\u0096\u0015(num14, dy);
							this.\u0004.StartPoint = new Point(num15, num16);
							num15 = xlsheet.\u0016\u0092\u0003(col) - xlsheet.\u0016\u0092\u0003(num13);
							num16 = xlsheet.\u0008\u0092\u0003(row) - xlsheet.\u0008\u0092\u0003(num14);
							num15 += (int)xlsheet.\u0097\u0096\u0015(col, dx2);
							num16 += (int)xlsheet.\u0098\u0096\u0015(row, dy2);
							this.\u0004.EndPoint = new Point(num15, num16);
						}
						long num17 = br.Position - position2;
						num -= (int)num17;
						num4 -= (int)num17;
					}
					else if (num3 == 61456 && num >= num4 && 8 == num4)
					{
						long position3 = br.Position;
						int num18 = br.\u0001\u0098\u0004();
						int num19 = br.\u0001\u0098\u0004();
						this.\u0004.StartPoint = new Point(0, 0);
						this.\u0004.EndPoint = new Point(C1XLBook.PixelsToTwips((double)num18), C1XLBook.PixelsToTwips((double)num19));
						long num20 = br.Position - position3;
						num -= (int)num20;
						num4 -= (int)num20;
					}
					else
					{
						if (num3 == 61455 && 24 <= num && 16 <= num4)
						{
							this.Sheet.Shapes.Remove(this.\u0004);
							return false;
						}
						if (num3 == 61451 || num3 == 61730)
						{
							int num21 = 0;
							int num22 = 0;
							int num23 = 0;
							Hashtable hashtable = new Hashtable();
							while (num4 >= 6 + num22 && num >= 6 + num22)
							{
								ushort num24 = br.\u0002\u0098\u0004();
								num4 -= 6;
								num -= 6;
								if ((num24 & 32768) == 0)
								{
									hashtable.Add(num24, br.\u0001\u0098\u0004());
								}
								else
								{
									int num25 = br.\u0001\u0098\u0004();
									if ((num24 & 4095) == 261 || (num24 & 4095) == 896 || (num24 & 4095) == 897)
									{
										num21 += num25;
									}
									else if ((num24 & 4095) == 898)
									{
										num23 = num25;
									}
									num22 += num25;
								}
							}
							if (this.\u0004 != null && num3 == 61451)
							{
								if (extended)
								{
									ArrayList u001C = this.Book.\u001C;
									this.Book.\u001C = this.Book.\u001D;
									this.\u0004.ParseProperties(hashtable);
									this.Book.\u001C = u001C;
								}
								else
								{
									this.\u0004.ParseProperties(hashtable);
								}
								result = true;
							}
							while (num22 > 0 && num > 0)
							{
								int num26 = (num22 > num) ? num : num22;
								long position4 = br.Position + (long)num26;
								if (num26 % 2 == 0)
								{
									if (num21 > 0)
									{
										string text = br.\u0006\u0098\u0004(true, num21 / 2);
										string text2 = text;
										char[] separator = new char[1];
										string[] array2 = text2.Split(separator);
										if (this.\u0004 is XLPictureShape)
										{
											((XLPictureShape)this.\u0004).FileName = array2[0];
											this.\u0004.Name = ((array2.Length >= 2) ? array2[1] : string.Empty);
											this.\u0004.Description = ((array2.Length >= 3) ? array2[2] : string.Empty);
										}
										else if (this.\u0004 != null)
										{
											this.\u0004.Description = ((array2.Length >= 2) ? array2[1] : string.Empty);
											this.\u0004.Name = ((array2.Length >= 1) ? array2[0] : string.Empty);
										}
									}
									if (this.\u0004 != null && num23 > 0)
									{
										this.\u0004.Hyperlink = \u0080\u008F\u0004.\u0080\u009A\u0004(br);
									}
								}
								if (this.\u0004 is XLOpaqueShape && num3 == 61730)
								{
									((XLOpaqueShape)this.\u0004).UDefPropData = br.\u001D\u001E\u0004(num26);
								}
								br.Position = position4;
								num22 -= num26;
								num4 -= num26;
								num -= num26;
							}
							if (this.\u0004 != null && extended)
							{
								if (this.Sheet.PrintSettings.\u0012\u009D\u0004(this.\u0004 as XLPictureShape))
								{
								}
							}
							else if (this.\u0004 != null && !this.Sheet.Shapes.Contains(this.\u0004))
							{
								this.Sheet.Shapes.Add(this.\u0004);
							}
						}
						else if (num3 == 61450)
						{
							\u0018\u008F\u0004 u0018_u008F_u = (\u0018\u008F\u0004)(num2 >> 4);
							\u0018\u008F\u0004 u0018_u008F_u2 = u0018_u008F_u;
							if (u0018_u008F_u2 != \u0018\u008F\u0004.\u0001)
							{
								if (u0018_u008F_u2 != \u0018\u008F\u0004.\u0017\u0002)
								{
									if (u0018_u008F_u2 == \u0018\u008F\u0004.\u0080\u0004)
									{
										return false;
									}
									int num27 = 0;
									this.\u0004 = new XLOpaqueShape(this.Sheet);
									((XLOpaqueShape)this.\u0004).\u001E\u0099\u0004(u0018_u008F_u);
									if (this.\u0004.IsClientTextbox)
									{
										for (int i = this.\u0001.\u0002 + 1; i < this.\u0001.Count; i++)
										{
											if (this.\u0001[i].\u0001 != \u0007\u008F\u0004.\u0008)
											{
												num27++;
												if (num27 > 5 || (num27 == 3 && this.\u0001[i].\u0001 == \u0007\u008F\u0004.\u0019\u0002) || (num27 != 1 && this.\u0001[i].\u0001 == \u0007\u008F\u0004.\u0018\u0002) || (num27 != 2 && this.\u0001[i].\u0001 == \u0007\u008F\u0004.\u0014\u0002))
												{
													break;
												}
											}
										}
									}
								}
								else
								{
									this.\u0004 = new XLPictureShape(this.Sheet, null);
								}
							}
							else
							{
								this.\u0004 = null;
							}
							ushort num28 = br.\u0002\u0098\u0004();
							if (this.\u0004 != null)
							{
								int num29 = (int)(1023 & num28);
								if (num29 == this.Sheet.Shapes.Count + 1)
								{
									this.\u0004.\u0002 = 1 + this.Sheet.Shapes.Count;
								}
								else
								{
									this.\u0004.\u0002 = num29;
								}
							}
							br.\u0001\u0098\u0004();
							br.\u0002\u0098\u0004();
							num4 -= 8;
							num -= 8;
						}
						else if (num3 == 61453)
						{
							int count2 = this.Sheet.Shapes.Count;
							if (count2 > 0 && this.Sheet.Shapes[count2 - 1].ShapeType == \u0018\u008F\u0004.\u0081\u0004)
							{
								result = true;
							}
						}
						else if (num3 == 61458)
						{
							num4 -= 24;
							num -= 24;
						}
						else if (num3 == 61442 && num4 > 0 && num == num4)
						{
							continue;
						}
					}
					if ((num2 & 15) == 15 && num >= 0)
					{
						if (num4 <= num)
						{
						}
					}
					else if (num >= 0)
					{
						int num30 = (num4 > num) ? num : num4;
						if (num30 > 0)
						{
							br.Position += (long)num30;
							num -= num30;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x000160D0 File Offset: 0x000128D0
		internal static ImageFormat \u000E\u009B\u0004(byte type)
		{
			switch (type)
			{
			case 2:
				return ImageFormat.Emf;
			case 3:
				return ImageFormat.Wmf;
			case 5:
				return ImageFormat.Jpeg;
			case 6:
				return ImageFormat.Png;
			case 7:
				return ImageFormat.Bmp;
			}
			return ImageFormat.Gif;
		}

		// Token: 0x040002D5 RID: 725
		private \u008A\u008F\u0004 \u0001;

		// Token: 0x040002D6 RID: 726
		private Hashtable \u0002;

		// Token: 0x040002D7 RID: 727
		private object \u0003;

		// Token: 0x040002D8 RID: 728
		private XLShape \u0004;
	}
}
