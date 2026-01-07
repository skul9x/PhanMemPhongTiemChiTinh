using System;
using System.IO;

namespace Excel
{
	// Token: 0x02000042 RID: 66
	public static class ExcelReaderFactory
	{
		// Token: 0x0600019F RID: 415 RVA: 0x00006D00 File Offset: 0x00004F00
		public static IExcelDataReader CreateBinaryReader(Stream fileStream)
		{
			IExcelDataReader excelDataReader = new ExcelBinaryReader();
			excelDataReader.Initialize(fileStream);
			return excelDataReader;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00006D1C File Offset: 0x00004F1C
		public static IExcelDataReader CreateBinaryReader(Stream fileStream, ReadOption option)
		{
			IExcelDataReader excelDataReader = new ExcelBinaryReader(option);
			excelDataReader.Initialize(fileStream);
			return excelDataReader;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00006D38 File Offset: 0x00004F38
		public static IExcelDataReader CreateBinaryReader(Stream fileStream, bool convertOADate)
		{
			IExcelDataReader excelDataReader = ExcelReaderFactory.CreateBinaryReader(fileStream);
			((ExcelBinaryReader)excelDataReader).ConvertOaDate = convertOADate;
			return excelDataReader;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00006D5C File Offset: 0x00004F5C
		public static IExcelDataReader CreateBinaryReader(Stream fileStream, bool convertOADate, ReadOption readOption)
		{
			IExcelDataReader excelDataReader = ExcelReaderFactory.CreateBinaryReader(fileStream, readOption);
			((ExcelBinaryReader)excelDataReader).ConvertOaDate = convertOADate;
			return excelDataReader;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00006D80 File Offset: 0x00004F80
		public static IExcelDataReader CreateOpenXmlReader(Stream fileStream)
		{
			IExcelDataReader excelDataReader = new ExcelOpenXmlReader();
			excelDataReader.Initialize(fileStream);
			return excelDataReader;
		}
	}
}
