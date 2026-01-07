using System;
using System.IO;

namespace SubSonic.Sugar
{
	/// <summary>
	/// Summary for the Files class
	/// </summary>
	// Token: 0x0200007E RID: 126
	public static class Files
	{
		/// <summary>
		/// Read a text file and obtain it's contents.
		/// </summary>
		/// <param name="absolutePath">The complete file path to write to.</param>
		/// <returns>String containing the content of the file.</returns>
		// Token: 0x060006F0 RID: 1776 RVA: 0x00022E40 File Offset: 0x00021040
		public static string GetFileText(string absolutePath)
		{
			string result;
			using (StreamReader streamReader = new StreamReader(absolutePath))
			{
				result = streamReader.ReadToEnd();
			}
			return result;
		}

		/// <summary>
		/// Creates or opens a file for writing and writes text to it.
		/// </summary>
		/// <param name="absolutePath">The complete file path to write to.</param>
		/// <param name="fileText">A String containing text to be written to the file.</param>
		// Token: 0x060006F1 RID: 1777 RVA: 0x00022E78 File Offset: 0x00021078
		public static void CreateToFile(string absolutePath, string fileText)
		{
			using (StreamWriter streamWriter = File.CreateText(absolutePath))
			{
				streamWriter.Write(fileText);
			}
		}

		/// <summary>
		/// Update text within a file by replacing a substring within the file.
		/// </summary>
		/// <param name="absolutePath">The complete file path to write to.</param>
		/// <param name="lookFor">A String to be replaced.</param>
		/// <param name="replaceWith">A String to replace all occurrences of lookFor.</param>
		// Token: 0x060006F2 RID: 1778 RVA: 0x00022EB0 File Offset: 0x000210B0
		public static void UpdateFileText(string absolutePath, string lookFor, string replaceWith)
		{
			string fileText = Files.GetFileText(absolutePath).Replace(lookFor, replaceWith);
			Files.WriteToFile(absolutePath, fileText);
		}

		/// <summary>
		/// Writes out a string to a file.
		/// </summary>
		/// <param name="absolutePath">The complete file path to write to.</param>
		/// <param name="fileText">A String containing text to be written to the file.</param>
		// Token: 0x060006F3 RID: 1779 RVA: 0x00022ED4 File Offset: 0x000210D4
		public static void WriteToFile(string absolutePath, string fileText)
		{
			using (StreamWriter streamWriter = new StreamWriter(absolutePath, false))
			{
				streamWriter.Write(fileText);
			}
		}

		/// <summary>
		/// Display bytes as a suitable unit of measurement.
		/// </summary>
		/// <remarks>
		/// Uses 1024^x for the units as used by memory and file sizing. Do not use in
		/// telecommunications where 1000^x is the norm.
		/// </remarks>
		/// <param name="bytes">Number of bytes to display.</param>
		/// <returns>A String formatted with the number of bytes and suitable unit of measurement.</returns>
		// Token: 0x060006F4 RID: 1780 RVA: 0x00022F0C File Offset: 0x0002110C
		public static string FromByteCount(long bytes)
		{
			if (bytes > 1073741824m)
			{
				return string.Format("{0:0.00} GB", bytes / 1073741824m);
			}
			if (bytes > 1048576m)
			{
				return string.Format("{0:0.00} MB", bytes / 1048576m);
			}
			if (bytes > 1024m)
			{
				return string.Format("{0:0.00} KB", bytes / 1024m);
			}
			return string.Format("{0} B", bytes);
		}
	}
}
