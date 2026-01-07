using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GemBox.Spreadsheet;

// Token: 0x0200005C RID: 92
internal sealed class eq
{
	// Token: 0x0600037C RID: 892 RVA: 0x00020BDA File Offset: 0x0001FBDA
	private eq()
	{
	}

	// Token: 0x0600037D RID: 893 RVA: 0x00020BE4 File Offset: 0x0001FBE4
	static eq()
	{
		foreach (a6 a in eq.c)
		{
			eq.a.Add(a.e, a);
			eq.b.Add(a.f, a);
		}
	}

	// Token: 0x0600037E RID: 894 RVA: 0x00022400 File Offset: 0x00021400
	public static a6 a(string A_0)
	{
		return (a6)eq.a[A_0];
	}

	// Token: 0x0600037F RID: 895 RVA: 0x00022412 File Offset: 0x00021412
	public static a6 a(int A_0)
	{
		return (a6)eq.b[A_0];
	}

	// Token: 0x06000380 RID: 896 RVA: 0x0002242C File Offset: 0x0002142C
	public static byte[] a(object[] A_0, object[] A_1)
	{
		int num = 0;
		MemoryStream memoryStream2;
		MemoryStream memoryStream = memoryStream2 = new MemoryStream();
		try
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, new UnicodeEncoding()))
			{
				eq.a(binaryWriter, A_0, A_1, ref num);
				memoryStream.Capacity = (int)memoryStream.Length;
			}
		}
		finally
		{
			if (memoryStream2 != null)
			{
				((IDisposable)memoryStream2).Dispose();
			}
		}
		return memoryStream.GetBuffer();
	}

	// Token: 0x06000381 RID: 897 RVA: 0x000224A8 File Offset: 0x000214A8
	public static object[] a(object[] A_0, byte[] A_1, eq.a A_2, eq.b A_3)
	{
		if (A_0 == null)
		{
			return new object[0];
		}
		object[] sourceArray = new object[A_0.Length];
		int num = 0;
		using (MemoryStream memoryStream = new MemoryStream(A_1))
		{
			using (BinaryReader binaryReader = new BinaryReader(memoryStream, new UnicodeEncoding()))
			{
				eq.a(binaryReader, A_0, ref sourceArray, ref num, A_2, A_3);
			}
		}
		object[] array = new object[num];
		Array.Copy(sourceArray, array, num);
		return array;
	}

	// Token: 0x06000382 RID: 898 RVA: 0x00022534 File Offset: 0x00021534
	public static void a(BinaryReader A_0, object[] A_1, ref object[] A_2, ref int A_3, eq.a A_4, eq.b A_5)
	{
		foreach (object obj in A_1)
		{
			if (obj is string)
			{
				A_0.BaseStream.Position += (long)cj.f((string)obj);
			}
			else
			{
				if (obj is Type)
				{
					Type type = (Type)obj;
					if (type.IsEnum)
					{
						type = Enum.GetUnderlyingType(type);
					}
					string fullName;
					if ((fullName = type.FullName) != null)
					{
						if (ep.ab == null)
						{
							ep.ab = new Dictionary<string, int>(15)
							{
								{
									"System.Int16",
									0
								},
								{
									"System.UInt16",
									1
								},
								{
									"System.UInt32",
									2
								},
								{
									"System.UInt64",
									3
								},
								{
									"System.Byte",
									4
								},
								{
									"System.Char",
									5
								},
								{
									"System.Single",
									6
								},
								{
									"System.Double",
									7
								},
								{
									"GemBox.Spreadsheet.ExcelShortString",
									8
								},
								{
									"GemBox.Spreadsheet.ExcelLongString",
									9
								},
								{
									"GemBox.Spreadsheet.ExcelStringWithoutLength",
									10
								},
								{
									"GemBox.Spreadsheet.ExcelLongStrings",
									11
								},
								{
									"GemBox.Spreadsheet.CellRecordHeader",
									12
								},
								{
									"GemBox.Spreadsheet.SheetIndexes",
									13
								},
								{
									"GemBox.Spreadsheet.MsoBaseRecord",
									14
								}
							};
						}
						int num;
						if (ep.ab.TryGetValue(fullName, out num))
						{
							switch (num)
							{
							case 0:
								A_2[A_3] = A_0.ReadInt16();
								break;
							case 1:
								A_2[A_3] = A_0.ReadUInt16();
								break;
							case 2:
								A_2[A_3] = A_0.ReadUInt32();
								break;
							case 3:
								A_2[A_3] = A_0.ReadUInt64();
								break;
							case 4:
								A_2[A_3] = A_0.ReadByte();
								break;
							case 5:
								A_2[A_3] = A_0.ReadChar();
								break;
							case 6:
								A_2[A_3] = A_0.ReadSingle();
								break;
							case 7:
								A_2[A_3] = A_0.ReadDouble();
								break;
							case 8:
								A_2[A_3] = new ExcelShortString(A_0);
								break;
							case 9:
								A_2[A_3] = new ExcelLongString(A_0);
								break;
							case 10:
								A_2[A_3] = new ExcelStringWithoutLength(A_0, (int)A_5(A_2));
								break;
							case 11:
							{
								int a_ = A_4(A_2, null, (int)A_0.BaseStream.Length);
								A_2[A_3] = new ExcelLongStrings(A_0, a_, null);
								break;
							}
							case 12:
								A_2[A_3] = new CellRecordHeader(A_0);
								break;
							case 13:
								A_2[A_3] = new SheetIndexes(A_0);
								break;
							case 14:
								A_2[A_3] = fj.b(A_0);
								break;
							default:
								goto IL_2C4;
							}
							A_3++;
							goto IL_36A;
						}
					}
					IL_2C4:
					throw new Exception("Internal error: unsupported type in format: " + type.FullName);
				}
				if (!(obj is object[]))
				{
					throw new Exception("Internal error: wrong format in descriptor.");
				}
				object[] array = (object[])obj;
				int num2 = A_4(A_2, array, (int)A_0.BaseStream.Length);
				object[] sourceArray = new object[array.Length * num2];
				int num3 = 0;
				for (int j = 0; j < num2; j++)
				{
					eq.a(A_0, array, ref sourceArray, ref num3, A_4, A_5);
				}
				object[] array2 = new object[num3];
				Array.Copy(sourceArray, array2, num3);
				A_2[A_3] = array2;
				A_3++;
			}
			IL_36A:;
		}
	}

	// Token: 0x06000383 RID: 899 RVA: 0x000228BC File Offset: 0x000218BC
	public static bool a(a6 A_0, int A_1, bool A_2)
	{
		if (A_0 == null || !A_0.a() || A_0.g == A_1)
		{
			return true;
		}
		if (A_0.f == 430)
		{
			return false;
		}
		string str = string.Concat(new object[]
		{
			"Record should have size ",
			A_0.g,
			" and not ",
			A_1,
			"."
		});
		if (A_2)
		{
			throw new Exception("Internal error: " + str);
		}
		return false;
	}

	// Token: 0x06000384 RID: 900 RVA: 0x00022940 File Offset: 0x00021940
	private static void a(BinaryWriter A_0, object[] A_1, object[] A_2, ref int A_3)
	{
		foreach (object obj in A_1)
		{
			if (obj is string)
			{
				A_0.Write(cj.g((string)obj));
			}
			else
			{
				if (obj is Type)
				{
					object obj2 = A_2[A_3];
					Type type = (Type)obj;
					if (type.IsEnum)
					{
						type = Enum.GetUnderlyingType(type);
					}
					string fullName;
					if ((fullName = type.FullName) != null)
					{
						if (ep.ac == null)
						{
							ep.ac = new Dictionary<string, int>(14)
							{
								{
									"System.Int16",
									0
								},
								{
									"System.UInt16",
									1
								},
								{
									"System.UInt32",
									2
								},
								{
									"System.UInt64",
									3
								},
								{
									"System.Byte",
									4
								},
								{
									"System.Char",
									5
								},
								{
									"System.Single",
									6
								},
								{
									"System.Double",
									7
								},
								{
									"GemBox.Spreadsheet.ExcelShortString",
									8
								},
								{
									"GemBox.Spreadsheet.ExcelLongString",
									9
								},
								{
									"GemBox.Spreadsheet.ExcelStringWithoutLength",
									10
								},
								{
									"GemBox.Spreadsheet.ExcelLongStrings",
									11
								},
								{
									"GemBox.Spreadsheet.CellRecordHeader",
									12
								},
								{
									"GemBox.Spreadsheet.SheetIndexes",
									13
								}
							};
						}
						int num;
						if (ep.ac.TryGetValue(fullName, out num))
						{
							switch (num)
							{
							case 0:
								A_0.Write((short)obj2);
								break;
							case 1:
								A_0.Write((ushort)obj2);
								break;
							case 2:
								A_0.Write((uint)obj2);
								break;
							case 3:
								A_0.Write((ulong)obj2);
								break;
							case 4:
								A_0.Write((byte)obj2);
								break;
							case 5:
								A_0.Write((char)obj2);
								break;
							case 6:
								A_0.Write((float)obj2);
								break;
							case 7:
								A_0.Write((double)obj2);
								break;
							case 8:
								((ExcelShortString)obj2).b(A_0);
								break;
							case 9:
								((ExcelLongString)obj2).b(A_0);
								break;
							case 10:
								((ExcelStringWithoutLength)obj2).b(A_0);
								break;
							case 11:
								((ExcelLongStrings)obj2).b(A_0);
								break;
							case 12:
								((CellRecordHeader)obj2).b(A_0);
								break;
							case 13:
								((SheetIndexes)obj2).b(A_0);
								break;
							default:
								goto IL_259;
							}
							A_3++;
							goto IL_2B7;
						}
					}
					IL_259:
					throw new Exception("Internal error: unsupported type in format: " + type.FullName);
				}
				if (!(obj is object[]))
				{
					throw new Exception("Internal error: wrong format in descriptor.");
				}
				object[] array = A_2[A_3] as object[];
				int j = 0;
				while (j < array.Length)
				{
					eq.a(A_0, (object[])obj, array, ref j);
				}
				A_3++;
			}
			IL_2B7:;
		}
	}

	// Token: 0x06000385 RID: 901 RVA: 0x00022C18 File Offset: 0x00021C18
	internal static en a(string A_0, int A_1, BinaryReader A_2, en A_3, bf A_4)
	{
		switch (A_0)
		{
		case "StyleRecord":
			return new di(A_1, A_2, A_3, A_4);
		case "PaletteRecord":
			return new fk(A_1, A_2, A_3, A_4);
		case "IndexRecord":
			return new g(A_1, A_2, A_3, A_4);
		case "RowRecord":
			return new ax(A_1, A_2, A_3, A_4);
		case "LabelSSTRecord":
			return new bs(A_1, A_2, A_3, A_4);
		case "MulBlankRecord":
			return new l(A_1, A_2, A_3, A_4);
		case "DBCellRecord":
			return new bm(A_1, A_2, A_3, A_4);
		case "RKRecord":
			return new c6(A_1, A_2, A_3, A_4);
		case "MulRKRecord":
			return new dt(A_1, A_2, A_3, A_4);
		case "FormulaRecord":
			return new @do(A_1, A_2, A_3, A_4);
		case "BoundSheetRecord":
			return new eg(A_1, A_2, A_3, A_4);
		case "SSTRecord":
			return new bc(A_1, A_2, A_3, A_4);
		case "ContinueRecord":
			return new co(A_1, A_2, A_3, A_4);
		case "ExtSSTRecord":
			return new b6(A_1, A_2, A_3, A_4);
		case "Window2Record":
			return new c(A_1, A_2, A_3, A_4);
		case "MergedCellsRecord":
			return new cn(A_1, A_2, A_3, A_4);
		case "HorizontalPageBreaksRecord":
			return new em(A_1, A_2, A_3, A_4);
		case "VerticalPageBreaksRecord":
			return new bj(A_1, A_2, A_3, A_4);
		case "ExternsheetRecord":
			return new eo(A_1, A_2, A_3, A_4);
		case "NameRecord":
			return new br(A_1, A_2, A_3, A_4);
		case "SupBookRecord":
			return new ez(A_1, A_2, A_3, A_4);
		case "MsoDrawingRecord":
			return new s(A_1, A_2, A_3, A_4);
		case "MsoDrawingGroupRecord":
			return new e5(A_1, A_2, A_3, A_4);
		case "NoteRecord":
			return new ba(A_1, A_2, A_3, A_4);
		case "ObjRecord":
			return new bt(A_1, A_2, A_3, A_4);
		case "TxoRecord":
			return new c1(A_1, A_2, A_3, A_4);
		case "HeaderRecord":
			return new e4(A_1, A_2, A_3, A_4);
		case "FooterRecord":
			return new fb(A_1, A_2, A_3, A_4);
		}
		throw new SpreadsheetException("Internal error: record class not listed in switch statement.");
	}

	// Token: 0x040002A5 RID: 677
	private static Hashtable a = new Hashtable();

	// Token: 0x040002A6 RID: 678
	private static Hashtable b = new Hashtable();

	// Token: 0x040002A7 RID: 679
	public static a6[] c = new a6[]
	{
		new a6("BOF", 2057, 16, "XLSRecord", new object[]
		{
			"00 06",
			typeof(d6),
			"BB 0D",
			"CC 07",
			"00 00 00 00",
			"00 06 00 00"
		}),
		new a6("Protect", 18, 2, "XLSRecord", new object[]
		{
			typeof(ushort)
		}),
		new a6("DefaultRowHeight", 549, 4, "XLSRecord", new object[]
		{
			typeof(ea),
			typeof(ushort)
		}),
		new a6("DefaultColumnWidth", 85, 2, "XLSRecord", new object[]
		{
			typeof(ushort)
		}),
		new a6("Window1", 61, 18, "XLSRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(w),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort)
		}),
		new a6("Font", 49, -1, "XLSRecord", new object[]
		{
			typeof(ushort),
			typeof(ex),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(byte),
			"00",
			"00",
			"00",
			typeof(ExcelShortString)
		}),
		new a6("Format", 1054, -1, "XLSRecord", new object[]
		{
			typeof(ushort),
			typeof(ExcelLongString)
		}),
		new a6("XF", 224, 20, "XLSRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			typeof(fd),
			typeof(byte),
			typeof(byte),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(uint),
			typeof(ushort)
		}),
		new a6("Style", 659, -1, "StyleRecord", new object[]
		{
			typeof(ushort),
			typeof(byte),
			typeof(byte)
		}),
		new a6("Palette", 146, -1, "PaletteRecord", new object[]
		{
			typeof(ushort),
			new object[]
			{
				typeof(byte),
				typeof(byte),
				typeof(byte),
				typeof(byte)
			}
		}),
		new a6("Index", 523, -1, "IndexRecord", new object[]
		{
			"00 00 00 00",
			typeof(uint),
			typeof(uint),
			"00 00 00 00",
			new object[]
			{
				typeof(uint)
			}
		}),
		new a6("ColumnInfo", 125, 12, "XLSRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(b2),
			"00 00"
		}),
		new a6("Dimensions", 512, 14, "XLSRecord", new object[]
		{
			typeof(uint),
			typeof(uint),
			typeof(ushort),
			typeof(ushort),
			"00 00"
		}),
		new a6("Row", 520, 16, "RowRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			"00 00",
			"00 00",
			typeof(al),
			typeof(ushort)
		}),
		new a6("LabelSST", 253, 10, "LabelSSTRecord", new object[]
		{
			typeof(CellRecordHeader),
			typeof(uint)
		}),
		new a6("Label", 516, -1, "XLSRecord", new object[]
		{
			typeof(CellRecordHeader),
			typeof(ExcelLongString)
		}),
		new a6("BoolErr", 517, 8, "XLSRecord", new object[]
		{
			typeof(CellRecordHeader),
			typeof(byte),
			typeof(byte)
		}),
		new a6("Blank", 513, 6, "XLSRecord", new object[]
		{
			typeof(CellRecordHeader)
		}),
		new a6("MulBlank", 190, -1, "MulBlankRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			new object[]
			{
				typeof(ushort)
			},
			typeof(ushort)
		}),
		new a6("DBCell", 215, -1, "DBCellRecord", new object[]
		{
			typeof(uint),
			new object[]
			{
				typeof(ushort)
			}
		}),
		new a6("RK", 638, 10, "RKRecord", new object[]
		{
			typeof(CellRecordHeader),
			typeof(uint)
		}),
		new a6("MulRK", 189, -1, "MulRKRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			new object[]
			{
				typeof(ushort),
				typeof(uint)
			},
			typeof(ushort)
		}),
		new a6("Number", 515, 14, "XLSRecord", new object[]
		{
			typeof(CellRecordHeader),
			typeof(double)
		}),
		new a6("Formula", 6, -1, "FormulaRecord", new object[]
		{
			typeof(CellRecordHeader),
			new object[]
			{
				typeof(byte)
			},
			typeof(fo),
			"00 00 00 00",
			typeof(ushort),
			new object[]
			{
				typeof(byte)
			}
		}),
		new a6("BoundSheet", 133, -1, "BoundSheetRecord", new object[]
		{
			typeof(uint),
			typeof(SheetVisibility),
			typeof(dm),
			typeof(ExcelShortString)
		}),
		new a6("SST", 252, -1, "SSTRecord", new object[]
		{
			typeof(uint),
			typeof(uint),
			typeof(ExcelLongStrings)
		}),
		new a6("Continue", 60, -1, "ContinueRecord", new object[]
		{
			typeof(ExcelLongStrings)
		}),
		new a6("ExtSST", 255, -1, "ExtSSTRecord", new object[]
		{
			typeof(ushort),
			new object[]
			{
				typeof(uint),
				typeof(ushort),
				"00 00"
			}
		}),
		new a6("Window2", 574, -1, "Window2Record", null),
		new a6("PANE", 65, 10, "XLSRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort)
		}),
		new a6("MergedCells", 229, -1, "MergedCellsRecord", new object[]
		{
			typeof(ushort),
			new object[]
			{
				typeof(ushort),
				typeof(ushort),
				typeof(ushort),
				typeof(ushort)
			}
		}),
		new a6("WSBool", 129, 2, "XLSRecord", new object[]
		{
			typeof(fa)
		}),
		new a6("Guts", 128, 8, "XLSRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort)
		}),
		new a6("HORIZONTALPAGEBREAKS", 27, -1, "HorizontalPageBreaksRecord", new object[]
		{
			typeof(ushort),
			new object[]
			{
				typeof(ushort),
				typeof(ushort),
				typeof(ushort)
			}
		}),
		new a6("VERTICALPAGEBREAKS", 26, -1, "VerticalPageBreaksRecord", new object[]
		{
			typeof(ushort),
			new object[]
			{
				typeof(ushort),
				typeof(ushort),
				typeof(ushort)
			}
		}),
		new a6("SCL", 160, 4, "XLSRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort)
		}),
		new a6("SETUP", 161, 34, "XLSRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(dd),
			typeof(ushort),
			typeof(ushort),
			typeof(double),
			typeof(double),
			typeof(ushort)
		}),
		new a6("EXTERNSHEET", 23, -1, "ExternsheetRecord", new object[]
		{
			typeof(ushort),
			new object[]
			{
				typeof(SheetIndexes)
			}
		}),
		new a6("NAME", 24, -1, "NameRecord", new object[]
		{
			new object[]
			{
				typeof(byte)
			},
			typeof(byte),
			typeof(ushort),
			"00 00",
			typeof(ushort),
			"00 00 00 00",
			typeof(ExcelStringWithoutLength),
			new object[]
			{
				typeof(byte)
			}
		}),
		new a6("SUPBOOK", 430, 4, "SupBookRecord", new object[]
		{
			typeof(ushort),
			"01 04"
		}),
		new a6("EOF", 10, 0, "XLSRecord", null),
		new a6("MSODRAWING", 236, -1, "MsoDrawingRecord", new object[]
		{
			typeof(MsoBaseRecord)
		}),
		new a6("MSODRAWINGGROUP", 235, -1, "MsoDrawingGroupRecord", new object[]
		{
			typeof(MsoBaseRecord)
		}),
		new a6("MSOFBTCLIENTDATA", 61457, -1, "MsofbtClientDataRecord", null),
		new a6("MSOFBTCLIENTTEXTBOX", 61453, -1, "MsofbtClientTextBoxRecord", new object[]
		{
			new object[]
			{
				typeof(byte)
			}
		}),
		new a6("MSOFBTSPGR", 61449, -1, "MsofbtSpgrRecord", null),
		new a6("MSOFBTSPCONTAINER", 61444, -1, "MsoContainerRecord", null),
		new a6("MSOFBTDG", 61448, -1, "MsofbtDgRecord", null),
		new a6("MsofbtOptRecord", 61451, -1, "MsofbtOptRecord", null),
		new a6("MSOFBTDGCONTAINER", 61442, -1, "MsoContainerRecord", null),
		new a6("MSOFBTCLIENTANCHOR", 61456, -1, "MsofbtClientAnchorRecord", new object[]
		{
			"00 00 00 00",
			typeof(uint),
			typeof(uint),
			typeof(uint),
			typeof(uint)
		}),
		new a6("MSOFBTSP", 61450, -1, "MsofbtSpRecord", new object[]
		{
			typeof(uint),
			typeof(byte),
			typeof(byte),
			"00 00 00 00 00 00"
		}),
		new a6("MSOFBTBSTORECONTAINER", 61441, -1, "MsoContainerRecord", null),
		new a6("MSOFBTDGG", 61446, -1, "MsofbtDggRecord", null),
		new a6("MSOFBTDGGCONTAINER", 61440, -1, "MsoContainerRecord", null),
		new a6("MSOFBTSPGRCONTAINER", 61443, -1, "MsoContainerRecord", null),
		new a6("MSOFBTBSE", 61447, -1, "MsofbtBseRecord", new object[]
		{
			"06",
			"06",
			typeof(uint),
			"01 00 00 00",
			"00 00 00 00",
			"00",
			typeof(byte),
			"00",
			"00",
			typeof(ej),
			typeof(byte[])
		}),
		new a6("NOTE", 28, -1, "NoteRecord", new object[]
		{
			typeof(ushort),
			typeof(ushort),
			typeof(ushort),
			typeof(ushort)
		}),
		new a6("OBJ", 93, -1, "ObjRecord", new object[]
		{
			new object[]
			{
				typeof(byte)
			}
		}),
		new a6("HASBASIC", 211, 0, "XLSRecord", null),
		new a6("TXO", 438, -1, "TxoRecord", new object[]
		{
			new object[]
			{
				typeof(byte)
			}
		}),
		new a6("DATEMODE", 34, 2, "XLSRecord", new object[]
		{
			typeof(ushort)
		}),
		new a6("HEADER", 20, -1, "HeaderRecord", null),
		new a6("FOOTER", 21, -1, "FooterRecord", null),
		new a6("WRITEPROT", 134, -2, "XLSRecord", null),
		new a6("WRITEACCESS", 92, -2, "XLSRecord", null),
		new a6("FILESHARING", 91, -2, "XLSRecord", null),
		new a6("CODEPAGE", 66, -2, "XLSRecord", new object[]
		{
			typeof(byte),
			typeof(byte)
		}),
		new a6("WINDOWPROTECT", 25, -2, "XLSRecord", null),
		new a6("OBJECTPROTECT", 99, -2, "XLSRecord", null),
		new a6("HIDEOBJ", 141, -2, "XLSRecord", null),
		new a6("PRECISION", 14, -2, "XLSRecord", null),
		new a6("REFRESHALL", 439, -2, "XLSRecord", null),
		new a6("BOOKBOOL", 218, -2, "XLSRecord", null),
		new a6("USESELFS", 352, -2, "XLSRecord", null),
		new a6("COUNTRY", 140, -2, "XLSRecord", null),
		new a6("CALCCOUNT", 12, -2, "XLSRecord", null),
		new a6("CALCMODE", 13, -2, "XLSRecord", null),
		new a6("REFMODE", 15, -2, "XLSRecord", null),
		new a6("DELTA", 16, -2, "XLSRecord", null),
		new a6("ITERATION", 17, -2, "XLSRecord", null),
		new a6("SAVERECALC", 95, -2, "XLSRecord", null),
		new a6("PRINTHEADERS", 42, -2, "XLSRecord", null),
		new a6("PRINTGRIDLINES", 43, -2, "XLSRecord", null),
		new a6("GRIDSET", 130, -2, "XLSRecord", null),
		new a6("HCENTER", 131, -2, "XLSRecord", null),
		new a6("VCENTER", 132, -2, "XLSRecord", null),
		new a6("LEFTMARGIN", 38, -2, "XLSRecord", null),
		new a6("RIGHTMARGIN", 39, -2, "XLSRecord", null),
		new a6("TOPMARGIN", 40, -2, "XLSRecord", null),
		new a6("BOTTOMMARGIN", 41, -2, "XLSRecord", null),
		new a6("SORT", 144, -2, "XLSRecord", null),
		new a6("SELECTION", 29, -2, "XLSRecord", null),
		new a6("STANDARDWIDTH", 153, 2, "XLSRecord", new object[]
		{
			typeof(ushort)
		}),
		new a6("LABELRANGES", 351, -2, "XLSRecord", null),
		new a6("CONDFMT", 432, -2, "XLSRecord", null),
		new a6("CF", 433, -2, "XLSRecord", null),
		new a6("HLINK", 440, -2, "XLSRecord", null),
		new a6("QUICKTIP", 2048, -2, "XLSRecord", null),
		new a6("DVAL", 434, -2, "XLSRecord", null),
		new a6("DV", 446, -2, "XLSRecord", null),
		new a6("SHEETLAYOUT", 2146, -2, "XLSRecord", null),
		new a6("SHEETPROTECTION", 2151, -2, "XLSRecord", null),
		new a6("RANGEPROTECTION", 2152, -2, "XLSRecord", null),
		new a6("SCENPROTECT", 221, -2, "XLSRecord", null),
		new a6("PASSWORD", 19, -2, "XLSRecord", null),
		new a6("SHRFMLA", 1212, -2, "XLSRecord", null),
		new a6("STRING", 519, -1, "XLSRecord", new object[]
		{
			typeof(ExcelLongString)
		}),
		new a6("FILEPASS", 47, -2, "XLSRecord", null),
		new a6("MSODRAWINGSELECTION", 237, -2, "XLSRecord", null)
	};

	// Token: 0x0200005D RID: 93
	// (Invoke) Token: 0x06000387 RID: 903
	public delegate int a(object[] A_0, object[] A_1, int A_2);

	// Token: 0x0200005E RID: 94
	// (Invoke) Token: 0x0600038B RID: 907
	public delegate byte b(object[] A_0);
}
