using System;
using System.Diagnostics;
using System.Reflection;

// Token: 0x0200000E RID: 14
internal sealed class TraceWriter
{
	// Token: 0x0600009D RID: 157 RVA: 0x00004FC4 File Offset: 0x00003FC4
	public static void TraceError(string format, params object[] args)
	{
		if (TraceWriter.Switch.TraceError)
		{
			Trace.WriteLine(string.Format(format, args), TraceWriter.GetCallingMethod(new StackTrace(1)));
		}
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00004FF4 File Offset: 0x00003FF4
	public static void TraceError(string value)
	{
		if (TraceWriter.Switch.TraceError)
		{
			Trace.WriteLine(value, TraceWriter.GetCallingMethod(new StackTrace(1)));
		}
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00005020 File Offset: 0x00004020
	public static void TraceInfo(string format, params object[] args)
	{
		if (TraceWriter.Switch.TraceInfo)
		{
			Trace.WriteLine(string.Format(format, args), TraceWriter.GetCallingMethod(new StackTrace(1)));
		}
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00005050 File Offset: 0x00004050
	public static void TraceInfo(string value)
	{
		if (TraceWriter.Switch.TraceInfo)
		{
			Trace.WriteLine(value, TraceWriter.GetCallingMethod(new StackTrace(1)));
		}
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x0000507C File Offset: 0x0000407C
	public static void TraceWarning(string format, params object[] args)
	{
		if (TraceWriter.Switch.TraceWarning)
		{
			Trace.WriteLine(string.Format(format, args), TraceWriter.GetCallingMethod(new StackTrace(1)));
		}
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x000050AC File Offset: 0x000040AC
	public static void TraceWarning(string value)
	{
		if (TraceWriter.Switch.TraceWarning)
		{
			Trace.WriteLine(value, TraceWriter.GetCallingMethod(new StackTrace(1)));
		}
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x000050D8 File Offset: 0x000040D8
	public static void TraceVerbose(string format, params object[] args)
	{
		if (TraceWriter.Switch.TraceVerbose)
		{
			Trace.WriteLine(string.Format(format, args), TraceWriter.GetCallingMethod(new StackTrace(1)));
		}
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00005108 File Offset: 0x00004108
	public static void TraceVerbose(string value)
	{
		if (TraceWriter.Switch.TraceVerbose)
		{
			Trace.WriteLine(value, TraceWriter.GetCallingMethod(new StackTrace(1)));
		}
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00005134 File Offset: 0x00004134
	private static string GetCallingMethod(StackTrace stack)
	{
		StackFrame frame = stack.GetFrame(0);
		string arg = frame.GetMethod().DeclaringType.ToString();
		string name = frame.GetMethod().Name;
		return string.Format("{0}.{1}", arg, name);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00005174 File Offset: 0x00004174
	private TraceWriter()
	{
	}

	// Token: 0x04000037 RID: 55
	public static TraceSwitch Switch = new TraceSwitch(Assembly.GetAssembly(typeof(TraceWriter)).GetName().Name, "Trace Helper Switch");
}
