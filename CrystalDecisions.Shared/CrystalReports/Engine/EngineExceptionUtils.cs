using System;
using System.ComponentModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000171 RID: 369
	[CLSCompliant(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class EngineExceptionUtils
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x000183FC File Offset: 0x000173FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void DoThrowException(string message, EngineExceptionErrorID id)
		{
			Exception ex = EngineExceptionUtils.CreateException(message, id, null);
			if (ex != null)
			{
				throw ex;
			}
			throw new InternalException(message, id);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00018428 File Offset: 0x00017428
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static Exception CreateException(string message, EngineExceptionErrorID id, Exception innerException)
		{
			if (id <= EngineExceptionErrorID.InvalidExportOptions)
			{
				if (id <= EngineExceptionErrorID.PageFormattingFailed)
				{
					switch (id)
					{
					case EngineExceptionErrorID.LoadingReportFailed:
					case EngineExceptionErrorID.SavingReportFailed:
						return new LoadSaveReportException(message, id, innerException);
					default:
						if (id == EngineExceptionErrorID.OutOfLicense)
						{
							return new OutOfLicenseException(message, id, innerException);
						}
						if (id == EngineExceptionErrorID.PageFormattingFailed)
						{
							return new FormattingException(message, id, innerException);
						}
						break;
					}
				}
				else
				{
					if (id == EngineExceptionErrorID.PrintingFailed)
					{
						return new PrintException(message, id, innerException);
					}
					if (id == EngineExceptionErrorID.ExportingFailed)
					{
						return new ExportException(message, id, innerException);
					}
					switch (id)
					{
					case EngineExceptionErrorID.InvalidArgument:
					case EngineExceptionErrorID.IndexOutOfBound:
					case EngineExceptionErrorID.InvalidPrintOptions:
					case EngineExceptionErrorID.InvalidExportOptions:
						return new InvalidArgumentException(message, id, innerException);
					}
				}
			}
			else if (id <= EngineExceptionErrorID.LogOnFailed)
			{
				switch (id)
				{
				case EngineExceptionErrorID.InvalidParameterField:
				case EngineExceptionErrorID.InvalidParameterValue:
					return new ParameterFieldException(message, id, innerException);
				case EngineExceptionErrorID.MissingParameterFieldCurrentValue:
					return new ParameterFieldCurrentValueException(message, id, innerException);
				default:
					if (id == EngineExceptionErrorID.DataSourceError)
					{
						return new DataSourceException(message, id, innerException);
					}
					if (id == EngineExceptionErrorID.LogOnFailed)
					{
						return new LogOnException(message, id, innerException);
					}
					break;
				}
			}
			else if (id <= EngineExceptionErrorID.InvalidFormula)
			{
				if (id == EngineExceptionErrorID.OpenSubreportFailed)
				{
					return new SubreportException(message, id, innerException);
				}
				if (id == EngineExceptionErrorID.InvalidFormula)
				{
					return new FormulaException(message, id, innerException);
				}
			}
			else
			{
				if (id == EngineExceptionErrorID.InvalidGroup)
				{
					return new InvalidGroupException(message, id, innerException);
				}
				if (id == EngineExceptionErrorID.InternalError)
				{
					return new InternalException(message, id, innerException);
				}
			}
			return null;
		}
	}
}
