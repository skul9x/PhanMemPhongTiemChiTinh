using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell.Interop;

namespace CrystalDecisions.VSDesigner.CodeGen
{
	// Token: 0x02000007 RID: 7
	public abstract class BaseCodeGenerator : IVsSingleFileGenerator
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002DE4 File Offset: 0x00001DE4
		public string FileNameSpace
		{
			get
			{
				return this.codeFileNameSpace;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002DFC File Offset: 0x00001DFC
		public string InputFilePath
		{
			get
			{
				return this.codeFilePath;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002E14 File Offset: 0x00001E14
		public IVsGeneratorProgress CodeGeneratorProgress
		{
			get
			{
				return this.codeGeneratorProgress;
			}
		}

		// Token: 0x0600002E RID: 46
		public abstract string GetDefaultExtension();

		// Token: 0x0600002F RID: 47
		public abstract byte[] GenerateCode(string inputFileName, string inputFileContent);

		// Token: 0x06000030 RID: 48 RVA: 0x00002E2C File Offset: 0x00001E2C
		protected virtual void GeneratorErrorCallback(bool warning, int level, string message, int line, int column)
		{
			IVsGeneratorProgress vsGeneratorProgress = this.CodeGeneratorProgress;
			if (vsGeneratorProgress != null)
			{
				int num = warning ? 1 : 0;
				vsGeneratorProgress.GeneratorError(num, (uint)level, message, (uint)line, (uint)column);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002E64 File Offset: 0x00001E64
		public void Generate(string wszInputFilePath, string bstrInputFileContents, string wszDefaultNamespace, out IntPtr pbstrOutputFileContents, out int pbstrOutputFileContentSize, IVsGeneratorProgress pGenerateProgress)
		{
			if (bstrInputFileContents == null)
			{
				throw new ArgumentNullException(bstrInputFileContents);
			}
			this.codeFilePath = wszInputFilePath;
			this.codeFileNameSpace = wszDefaultNamespace;
			this.codeGeneratorProgress = pGenerateProgress;
			byte[] array = this.GenerateCode(wszInputFilePath, bstrInputFileContents);
			if (array == null)
			{
				pbstrOutputFileContents = IntPtr.Zero;
				pbstrOutputFileContentSize = 0;
			}
			else
			{
				pbstrOutputFileContentSize = array.Length;
				pbstrOutputFileContents = Marshal.AllocCoTaskMem(pbstrOutputFileContentSize);
				Marshal.Copy(array, 0, pbstrOutputFileContents, pbstrOutputFileContentSize);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002EEC File Offset: 0x00001EEC
		protected byte[] StreamToBytes(Stream stream)
		{
			byte[] result;
			if (stream.Length == 0L)
			{
				result = new byte[0];
			}
			else
			{
				long position = stream.Position;
				stream.Position = 0L;
				byte[] array = new byte[(int)stream.Length];
				stream.Read(array, 0, array.Length);
				stream.Position = position;
				result = array;
			}
			return result;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002F4C File Offset: 0x00001F4C
		public int DefaultExtension(out string pbstrDefaultExtension)
		{
			pbstrDefaultExtension = this.GetDefaultExtension();
			return 0;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002F68 File Offset: 0x00001F68
		public int Generate(string wszInputFilePath, string bstrInputFileContents, string wszDefaultNamespace, IntPtr[] rgbOutputFileContents, out uint pcbOutput, IVsGeneratorProgress pGenerateProgress)
		{
			if (bstrInputFileContents == null)
			{
				throw new ArgumentNullException(bstrInputFileContents);
			}
			if (rgbOutputFileContents == null)
			{
				throw new ArgumentNullException();
			}
			this.codeFilePath = wszInputFilePath;
			this.codeFileNameSpace = wszDefaultNamespace;
			this.codeGeneratorProgress = pGenerateProgress;
			byte[] array = this.GenerateCode(wszInputFilePath, bstrInputFileContents);
			int result;
			if (array == null)
			{
				pcbOutput = 0U;
				result = -2147467259;
			}
			else
			{
				pcbOutput = (uint)array.Length;
				rgbOutputFileContents[0] = Marshal.AllocCoTaskMem(array.Length);
				Marshal.Copy(array, 0, rgbOutputFileContents[0], array.Length);
				result = 0;
			}
			return result;
		}

		// Token: 0x040000DB RID: 219
		private string codeFileNameSpace = string.Empty;

		// Token: 0x040000DC RID: 220
		private string codeFilePath = string.Empty;

		// Token: 0x040000DD RID: 221
		private IVsGeneratorProgress codeGeneratorProgress;
	}
}
