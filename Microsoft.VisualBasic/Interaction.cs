using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The Interaction module contains procedures used to interact with objects, applications, and systems. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000CF RID: 207
	[StandardModule]
	public sealed class Interaction
	{
		/// <summary>
		///               Runs an executable program and returns an integer containing the program's process ID if it is still running.
		///           </summary>
		/// <returns>
		///               Runs an executable program and returns an integer containing the program's process ID if it is still running.
		///           </returns>
		/// <param name="PathName">
		///               Required. String. Name of the program to execute, together with any required arguments and command-line switches. <paramref name="PathName" /> can also include the drive and the directory path or folder.
		///
		///               If you do not know the path to the program, you can use the My.Computer.FileSystem.GetFiles Method to locate it. For example, you can call My.Computer.FileSystem.GetFiles("C:\", True, "testFile.txt"), which returns the full path of every file named testFile.txt anywhere on drive C:\.
		///           </param>
		/// <param name="Style">
		///               Optional. AppWinStyle. A value chosen from the AppWinStyle Enumeration specifying the style of the window in which the program is to run. If <paramref name="Style" /> is omitted, Shell uses AppWinStyle.MinimizedFocus, which starts the program minimized and with focus. 
		///           </param>
		/// <param name="Wait">
		///               Optional. Boolean. A value indicating whether the Shell function should wait for completion of the program. If <paramref name="Wait" /> is omitted, Shell uses False.
		///           </param>
		/// <param name="Timeout">
		///               Optional. Integer. The number of milliseconds to wait for completion if <paramref name="Wait" /> is True. If <paramref name="Timeout" /> is omitted, Shell uses -1, which means there is no timeout and Shell does not return until the program finishes. Therefore, if you omit <paramref name="Timeout" /> or set it to -1, it is possible that Shell might never return control to your program.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="AllWindows" />
		/// </PermissionSet>
		// Token: 0x060007A9 RID: 1961 RVA: 0x0003B094 File Offset: 0x0003A094
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static int Shell(string PathName, AppWinStyle Style = AppWinStyle.MinimizedFocus, bool Wait = false, int Timeout = -1)
		{
			NativeTypes.STARTUPINFO startupinfo = new NativeTypes.STARTUPINFO();
			NativeTypes.PROCESS_INFORMATION process_INFORMATION = new NativeTypes.PROCESS_INFORMATION();
			try
			{
				new UIPermission(UIPermissionWindow.AllWindows).Demand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			if (PathName == null)
			{
				throw new NullReferenceException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"Pathname"
				}));
			}
			if (Style < AppWinStyle.Hide || Style > (AppWinStyle)9)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Style"
				}));
			}
			NativeMethods.GetStartupInfo(startupinfo);
			int result;
			try
			{
				startupinfo.dwFlags = 1;
				startupinfo.wShowWindow = (short)Style;
				IntPtr lpEnvironment;
				int num = NativeMethods.CreateProcess(null, PathName, null, null, false, 32, lpEnvironment, null, startupinfo, process_INFORMATION);
				try
				{
					if (num != 0)
					{
						if (Wait)
						{
							num = NativeMethods.WaitForSingleObject(process_INFORMATION.hProcess, Timeout);
							if (num == 0)
							{
								result = 0;
							}
							else
							{
								result = process_INFORMATION.dwProcessId;
							}
						}
						else
						{
							NativeMethods.WaitForInputIdle(process_INFORMATION.hProcess, 10000);
							result = process_INFORMATION.dwProcessId;
						}
					}
					else
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						if (lastWin32Error == 5)
						{
							throw ExceptionUtils.VbMakeException(70);
						}
						throw ExceptionUtils.VbMakeException(53);
					}
				}
				finally
				{
					process_INFORMATION.Dispose();
				}
			}
			finally
			{
				startupinfo.Dispose();
			}
			return result;
		}

		/// <summary>
		///               Activates an application that is already running.
		///           </summary>
		/// <param name="ProcessId">Integer specifying the Win32 process ID number assigned to this process. You can use the ID returned by the Shell Function, provided it is not zero.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="AllWindows" />
		/// </PermissionSet>
		// Token: 0x060007AA RID: 1962 RVA: 0x0003B1CC File Offset: 0x0003A1CC
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static void AppActivate(int ProcessId)
		{
			IntPtr window = NativeMethods.GetWindow(NativeMethods.GetDesktopWindow(), 5);
			int num;
			while (window != IntPtr.Zero)
			{
				SafeNativeMethods.GetWindowThreadProcessId(window, ref num);
				if (num == ProcessId && SafeNativeMethods.IsWindowEnabled(window) && SafeNativeMethods.IsWindowVisible(window))
				{
					break;
				}
				window = NativeMethods.GetWindow(window, 2);
			}
			if (window == IntPtr.Zero)
			{
				window = NativeMethods.GetWindow(NativeMethods.GetDesktopWindow(), 5);
				while (window != IntPtr.Zero)
				{
					SafeNativeMethods.GetWindowThreadProcessId(window, ref num);
					if (num == ProcessId)
					{
						break;
					}
					window = NativeMethods.GetWindow(window, 2);
				}
			}
			if (window == IntPtr.Zero)
			{
				throw new ArgumentException(Utils.GetResourceString("ProcessNotFound", new string[]
				{
					Conversions.ToString(ProcessId)
				}));
			}
			Interaction.AppActivateHelper(window);
		}

		/// <summary>
		///               Activates an application that is already running.
		///           </summary>
		/// <param name="Title">String expression specifying the title in the title bar of the application you want to activate. You can use the title assigned to the application when it was launched.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="AllWindows" />
		/// </PermissionSet>
		// Token: 0x060007AB RID: 1963 RVA: 0x0003B28C File Offset: 0x0003A28C
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static void AppActivate(string Title)
		{
			string text = null;
			IntPtr intPtr = NativeMethods.FindWindow(ref text, ref Title);
			if (intPtr == IntPtr.Zero)
			{
				string text2 = string.Empty;
				StringBuilder stringBuilder = new StringBuilder(511);
				int num = Strings.Len(Title);
				intPtr = NativeMethods.GetWindow(NativeMethods.GetDesktopWindow(), 5);
				while (intPtr != IntPtr.Zero)
				{
					int windowText = NativeMethods.GetWindowText(intPtr, stringBuilder, stringBuilder.Capacity);
					text2 = stringBuilder.ToString();
					if (windowText >= num && string.Compare(text2, 0, Title, 0, num, StringComparison.OrdinalIgnoreCase) == 0)
					{
						break;
					}
					intPtr = NativeMethods.GetWindow(intPtr, 2);
				}
				if (intPtr == IntPtr.Zero)
				{
					intPtr = NativeMethods.GetWindow(NativeMethods.GetDesktopWindow(), 5);
					while (intPtr != IntPtr.Zero)
					{
						int windowText = NativeMethods.GetWindowText(intPtr, stringBuilder, stringBuilder.Capacity);
						text2 = stringBuilder.ToString();
						if (windowText >= num && string.Compare(Strings.Right(text2, num), 0, Title, 0, num, StringComparison.OrdinalIgnoreCase) == 0)
						{
							break;
						}
						intPtr = NativeMethods.GetWindow(intPtr, 2);
					}
				}
			}
			if (intPtr == IntPtr.Zero)
			{
				throw new ArgumentException(Utils.GetResourceString("ProcessNotFound", new string[]
				{
					Title
				}));
			}
			Interaction.AppActivateHelper(intPtr);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0003B3B0 File Offset: 0x0003A3B0
		private static void AppActivateHelper(IntPtr hwndApp)
		{
			try
			{
				new UIPermission(UIPermissionWindow.AllWindows).Demand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			if (!SafeNativeMethods.IsWindowEnabled(hwndApp) || !SafeNativeMethods.IsWindowVisible(hwndApp))
			{
				IntPtr window = NativeMethods.GetWindow(hwndApp, 0);
				while (window != IntPtr.Zero)
				{
					if (NativeMethods.GetWindow(window, 4) == hwndApp)
					{
						if (SafeNativeMethods.IsWindowEnabled(window) && SafeNativeMethods.IsWindowVisible(window))
						{
							break;
						}
						hwndApp = window;
						window = NativeMethods.GetWindow(hwndApp, 0);
					}
					window = NativeMethods.GetWindow(window, 2);
				}
				if (window == IntPtr.Zero)
				{
					throw new ArgumentException(Utils.GetResourceString("ProcessNotFound"));
				}
				hwndApp = window;
			}
			int num;
			NativeMethods.AttachThreadInput(0, SafeNativeMethods.GetWindowThreadProcessId(hwndApp, ref num), 1);
			NativeMethods.SetForegroundWindow(hwndApp);
			NativeMethods.SetFocus(hwndApp);
			NativeMethods.AttachThreadInput(0, SafeNativeMethods.GetWindowThreadProcessId(hwndApp, ref num), 0);
		}

		/// <summary>
		///               Returns the argument portion of the command line used to start Visual Basic or an executable program developed with Visual Basic. The My feature provides greater productivity and performance than the Command function. For more information, see My.Application.CommandLineArgs Property.
		///           </summary>
		/// <returns>
		///               Returns the argument portion of the command line used to start Visual Basic or an executable program developed with Visual Basic.
		///
		///               The My feature provides greater productivity and performance than the Command function. For more information, see My.Application.CommandLineArgs Property.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Read="Path" />
		/// </PermissionSet>
		// Token: 0x060007AD RID: 1965 RVA: 0x0003B484 File Offset: 0x0003A484
		public static string Command()
		{
			new EnvironmentPermission(EnvironmentPermissionAccess.Read, "Path").Demand();
			if (Interaction.m_CommandLine == null)
			{
				string text = Environment.CommandLine;
				if (text == null || text.Length == 0)
				{
					return "";
				}
				int length = Environment.GetCommandLineArgs()[0].Length;
				int num;
				do
				{
					num = text.IndexOf('"', num);
					if (num >= 0 && num <= length)
					{
						text = text.Remove(num, 1);
					}
				}
				while (num >= 0 && num <= length);
				if (num == 0 || num > text.Length)
				{
					Interaction.m_CommandLine = "";
				}
				else
				{
					Interaction.m_CommandLine = Strings.LTrim(text.Substring(length));
				}
			}
			return Interaction.m_CommandLine;
		}

		/// <summary>
		///               Returns the string associated with an operating-system environment variable. 
		///           </summary>
		/// <returns>
		///               Returns the string associated with an operating-system environment variable. 
		///           </returns>
		/// <param name="Expression">
		///               Required. Expression that evaluates either a string containing the name of an environment variable, or an integer corresponding to the numeric order of an environment string in the environment-string table.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060007AE RID: 1966 RVA: 0x0003B520 File Offset: 0x0003A520
		public static string Environ(int Expression)
		{
			if (Expression <= 0 || Expression > 255)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_Range1toFF1", new string[]
				{
					"Expression"
				}));
			}
			if (Interaction.m_SortedEnvList == null)
			{
				object environSyncObject = Interaction.m_EnvironSyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(environSyncObject);
				lock (environSyncObject)
				{
					if (Interaction.m_SortedEnvList == null)
					{
						new EnvironmentPermission(PermissionState.Unrestricted).Assert();
						Interaction.m_SortedEnvList = new SortedList(Environment.GetEnvironmentVariables());
						PermissionSet.RevertAssert();
					}
				}
			}
			if (Expression > Interaction.m_SortedEnvList.Count)
			{
				return "";
			}
			checked
			{
				string text = Interaction.m_SortedEnvList.GetKey(Expression - 1).ToString();
				string str = Interaction.m_SortedEnvList.GetByIndex(Expression - 1).ToString();
				new EnvironmentPermission(EnvironmentPermissionAccess.Read, text).Demand();
				return text + "=" + str;
			}
		}

		/// <summary>
		///               Returns the string associated with an operating-system environment variable. 
		///           </summary>
		/// <returns>
		///               Returns the string associated with an operating-system environment variable. 
		///           </returns>
		/// <param name="Expression">
		///               Required. Expression that evaluates either a string containing the name of an environment variable, or an integer corresponding to the numeric order of an environment string in the environment-string table.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060007AF RID: 1967 RVA: 0x0003B608 File Offset: 0x0003A608
		public static string Environ(string Expression)
		{
			Expression = Strings.Trim(Expression);
			if (Expression.Length == 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Expression"
				}));
			}
			return Environment.GetEnvironmentVariable(Expression);
		}

		/// <summary>
		///               Sounds a tone through the computer's speaker.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="SafeSubWindows" />
		/// </PermissionSet>
		// Token: 0x060007B0 RID: 1968 RVA: 0x0003B64C File Offset: 0x0003A64C
		public static void Beep()
		{
			try
			{
				new UIPermission(UIPermissionWindow.SafeSubWindows).Demand();
			}
			catch (SecurityException ex)
			{
				try
				{
					new UIPermission(UIPermissionWindow.SafeTopLevelWindows).Demand();
				}
				catch (SecurityException ex2)
				{
					return;
				}
			}
			UnsafeNativeMethods.MessageBeep(0);
		}

		/// <summary>
		///               Displays a prompt in a dialog box, waits for the user to input text or click a button, and then returns a string containing the contents of the text box.
		///           </summary>
		/// <returns>
		///               Displays a prompt in a dialog box, waits for the user to input text or click a button, and then returns a string containing the contents of the text box.
		///           </returns>
		/// <param name="Prompt">
		///               Required String expression displayed as the message in the dialog box. The maximum length of <paramref name="Prompt" /> is approximately 1024 characters, depending on the width of the characters used. If <paramref name="Prompt" /> consists of more than one line, you can separate the lines using a carriage return character (Chr(13)), a line feed character (Chr(10)), or a carriage return/line feed combination (Chr(13) &amp; Chr(10)) between each line.
		///           </param>
		/// <param name="Title">
		///               Optional. String expression displayed in the title bar of the dialog box. If you omit <paramref name="Title" />, the application name is placed in the title bar.
		///           </param>
		/// <param name="DefaultResponse">
		///               Optional. String expression displayed in the text box as the default response if no other input is provided. If you omit <paramref name="DefaultResponse" />, the displayed text box is empty.
		///           </param>
		/// <param name="XPos">
		///               Optional. Numeric expression that specifies, in twips, the distance of the left edge of the dialog box from the left edge of the screen. If you omit <paramref name="XPos" />, the dialog box is centered horizontally.
		///           </param>
		/// <param name="YPos">
		///               Optional. Numeric expression that specifies, in twips, the distance of the upper edge of the dialog box from the top of the screen. If you omit <paramref name="YPos" />, the dialog box is positioned vertically approximately one-third of the way down the screen.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x060007B1 RID: 1969 RVA: 0x0003B69C File Offset: 0x0003A69C
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.UI)]
		public static string InputBox(string Prompt, string Title = "", string DefaultResponse = "", int XPos = -1, int YPos = -1)
		{
			IWin32Window parentWindow = null;
			IVbHost vbhost = HostServices.VBHost;
			if (vbhost != null)
			{
				parentWindow = vbhost.GetParentWindow();
			}
			if (Title.Length == 0)
			{
				if (vbhost == null)
				{
					Title = Interaction.GetTitleFromAssembly(Assembly.GetCallingAssembly());
				}
				else
				{
					Title = vbhost.GetWindowTitle();
				}
			}
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				Interaction.InputBoxHandler inputBoxHandler = new Interaction.InputBoxHandler(Prompt, Title, DefaultResponse, XPos, YPos, parentWindow);
				Thread thread = new Thread(new ThreadStart(inputBoxHandler.StartHere));
				thread.Start();
				thread.Join();
				return inputBoxHandler.Result;
			}
			return Interaction.InternalInputBox(Prompt, Title, DefaultResponse, XPos, YPos, parentWindow);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0003B72C File Offset: 0x0003A72C
		private static string GetTitleFromAssembly(Assembly CallingAssembly)
		{
			string result;
			try
			{
				result = CallingAssembly.GetName().Name;
			}
			catch (SecurityException ex)
			{
				string fullName = CallingAssembly.FullName;
				int num = fullName.IndexOf(',');
				if (num >= 0)
				{
					result = fullName.Substring(0, num);
				}
				else
				{
					result = "";
				}
			}
			return result;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0003B784 File Offset: 0x0003A784
		private static string InternalInputBox(string Prompt, string Title, string DefaultResponse, int XPos, int YPos, IWin32Window ParentWindow)
		{
			VBInputBox vbinputBox = new VBInputBox(Prompt, Title, DefaultResponse, XPos, YPos);
			vbinputBox.ShowDialog(ParentWindow);
			string output = vbinputBox.Output;
			vbinputBox.Dispose();
			return output;
		}

		/// <summary>
		///               Displays a message in a dialog box, waits for the user to click a button, and then returns an integer indicating which button the user clicked.
		///           </summary>
		/// <returns>
		///               Constant OK, Value 1. Constant Cancel, Value 2. Constant Abort, Value 3. Constant Retry, Value 4. Constant Ignore, Value 5. Constant Yes, Value 6. Constant No, Value 7. 
		///           </returns>
		/// <param name="Prompt">
		///               Required. String expression displayed as the message in the dialog box. The maximum length of <paramref name="Prompt" /> is approximately 1024 characters, depending on the width of the characters used. If <paramref name="Prompt" /> consists of more than one line, you can separate the lines using a carriage return character (Chr(13)), a line feed character (Chr(10)), or a carriage return/linefeed character combination (Chr(13) &amp; Chr(10)) between each line.
		///           </param>
		/// <param name="Buttons">
		///               Optional. Numeric expression that is the sum of values specifying the number and type of buttons to display, the icon style to use, the identity of the default button, and the modality of the message box. If you omit <paramref name="Buttons" />, the default value is zero.
		///           </param>
		/// <param name="Title">
		///               Optional. String expression displayed in the title bar of the dialog box. If you omit <paramref name="Title" />, the application name is placed in the title bar.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x060007B4 RID: 1972 RVA: 0x0003B7B4 File Offset: 0x0003A7B4
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.UI)]
		public static MsgBoxResult MsgBox(object Prompt, MsgBoxStyle Buttons = MsgBoxStyle.OkOnly, object Title = null)
		{
			string text = null;
			IWin32Window owner = null;
			IVbHost vbhost = HostServices.VBHost;
			if (vbhost != null)
			{
				owner = vbhost.GetParentWindow();
			}
			if ((Buttons & (MsgBoxStyle)15) > MsgBoxStyle.RetryCancel || (Buttons & (MsgBoxStyle)240) > MsgBoxStyle.Information || (Buttons & (MsgBoxStyle)3840) > MsgBoxStyle.DefaultButton3)
			{
				Buttons = MsgBoxStyle.OkOnly;
			}
			try
			{
				if (Prompt != null)
				{
					text = (string)Conversions.ChangeType(Prompt, typeof(string));
				}
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValueType2", new string[]
				{
					"Prompt",
					"String"
				}));
			}
			string caption;
			try
			{
				if (Title == null)
				{
					if (vbhost == null)
					{
						caption = Interaction.GetTitleFromAssembly(Assembly.GetCallingAssembly());
					}
					else
					{
						caption = vbhost.GetWindowTitle();
					}
				}
				else
				{
					caption = Conversions.ToString(Title);
				}
			}
			catch (StackOverflowException ex4)
			{
				throw ex4;
			}
			catch (OutOfMemoryException ex5)
			{
				throw ex5;
			}
			catch (ThreadAbortException ex6)
			{
				throw ex6;
			}
			catch (Exception)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValueType2", new string[]
				{
					"Title",
					"String"
				}));
			}
			return (MsgBoxResult)MessageBox.Show(owner, text, caption, (MessageBoxButtons)(Buttons & (MsgBoxStyle)15), (MessageBoxIcon)(Buttons & (MsgBoxStyle)240), (MessageBoxDefaultButton)(Buttons & (MsgBoxStyle)3840), (MessageBoxOptions)(Buttons & (MsgBoxStyle)(-4096)));
		}

		/// <summary>
		///               Selects and returns a value from a list of arguments.
		///           </summary>
		/// <returns>
		///               Selects and returns a value from a list of arguments.
		///           </returns>
		/// <param name="Index">
		///               Required. Double. Numeric expression that results in a value between 1 and the number of elements passed in the <paramref name="Choice" /> argument.
		///           </param>
		/// <param name="Choice">
		///               Required. Object parameter array. You can supply either a single variable or an expression that evaluates to the Object data type, to a list of Object variables or expressions separated by commas, or to a single-dimensional array of Object elements.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060007B5 RID: 1973 RVA: 0x0003B93C File Offset: 0x0003A93C
		public static object Choose(double Index, params object[] Choice)
		{
			int num = checked((int)Math.Round(unchecked(Conversion.Fix(Index) - 1.0)));
			if (Choice.Rank != 1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_RankEQOne1", new string[]
				{
					"Choice"
				}));
			}
			if (num < 0 || num > Choice.GetUpperBound(0))
			{
				return null;
			}
			return Choice[num];
		}

		/// <summary>
		///               Returns one of two objects, depending on the evaluation of an expression.
		///           </summary>
		/// <returns>
		///               Returns one of two objects, depending on the evaluation of an expression.
		///           </returns>
		/// <param name="Expression">
		///               Required. Boolean. The expression you want to evaluate.
		///           </param>
		/// <param name="TruePart">
		///               Required. Object. Returned if <paramref name="Expression" /> evaluates to True.
		///           </param>
		/// <param name="FalsePart">
		///               Required. Object. Returned if <paramref name="Expression" /> evaluates to False.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060007B6 RID: 1974 RVA: 0x0003B99C File Offset: 0x0003A99C
		public static object IIf(bool Expression, object TruePart, object FalsePart)
		{
			if (Expression)
			{
				return TruePart;
			}
			return FalsePart;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0003B9B0 File Offset: 0x0003A9B0
		internal static T IIf<T>(bool Condition, T TruePart, T FalsePart)
		{
			if (Condition)
			{
				return TruePart;
			}
			return FalsePart;
		}

		/// <summary>
		///               Returns a string representing the calculated range that contains a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the calculated range that contains a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Long. Whole number that you want to locate within one of the calculated ranges.
		///           </param>
		/// <param name="Start">
		///               Required. Long. Whole number that indicates the start of the set of calculated ranges. <paramref name="Start" /> cannot be less than 0.
		///           </param>
		/// <param name="Stop">
		///               Required. Long. Whole number that indicates the end of the set of calculated ranges. <paramref name="Stop" /> cannot be less than or equal to <paramref name="Start" />.
		///           </param>
		/// <param name="Interval">
		///               Required. Long. Whole number that indicates the size of each range calculated between <paramref name="Start" /> and <paramref name="Stop" />. <paramref name="Interval" /> cannot be less than 1.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060007B8 RID: 1976 RVA: 0x0003B9C4 File Offset: 0x0003A9C4
		public static string Partition(long Number, long Start, long Stop, long Interval)
		{
			string text = null;
			if (Start < 0L)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Start"
				}));
			}
			if (Stop <= Start)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Stop"
				}));
			}
			if (Interval < 1L)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Interval"
				}));
			}
			long num;
			bool flag;
			long num2;
			bool flag2;
			string expression;
			string expression2;
			checked
			{
				if (Number < Start)
				{
					num = Start - 1L;
					flag = true;
				}
				else if (Number > Stop)
				{
					num2 = Stop + 1L;
					flag2 = true;
				}
				else if (Interval == 1L)
				{
					num2 = Number;
					num = Number;
				}
				else
				{
					num2 = (Number - Start) / Interval * Interval + Start;
					num = num2 + Interval - 1L;
					if (num > Stop)
					{
						num = Stop;
					}
					if (num2 < Start)
					{
						num2 = Start;
					}
				}
				expression = Conversions.ToString(Stop + 1L);
				expression2 = Conversions.ToString(Start - 1L);
			}
			long num3;
			if (Strings.Len(expression) > Strings.Len(expression2))
			{
				num3 = (long)Strings.Len(expression);
			}
			else
			{
				num3 = (long)Strings.Len(expression2);
			}
			if (flag)
			{
				expression = Conversions.ToString(num);
				if (num3 < (long)Strings.Len(expression))
				{
					num3 = (long)Strings.Len(expression);
				}
			}
			if (flag)
			{
				Interaction.InsertSpaces(ref text, num3);
			}
			else
			{
				Interaction.InsertNumber(ref text, num2, num3);
			}
			text += ":";
			if (flag2)
			{
				Interaction.InsertSpaces(ref text, num3);
			}
			else
			{
				Interaction.InsertNumber(ref text, num, num3);
			}
			return text;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0003BB2C File Offset: 0x0003AB2C
		private static void InsertSpaces(ref string Buffer, long Spaces)
		{
			checked
			{
				while (Spaces > 0L)
				{
					Buffer += " ";
					Spaces -= 1L;
				}
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0003BB4C File Offset: 0x0003AB4C
		private static void InsertNumber(ref string Buffer, long Num, long Spaces)
		{
			string text = Conversions.ToString(Num);
			Interaction.InsertSpaces(ref Buffer, checked(Spaces - unchecked((long)Strings.Len(text))));
			Buffer += text;
		}

		/// <summary>
		///               Evaluates a list of expressions and returns an Object value corresponding to the first expression in the list that is True.
		///           </summary>
		/// <returns>
		///               Evaluates a list of expressions and returns an Object value corresponding to the first expression in the list that is True.
		///           </returns>
		/// <param name="VarExpr">
		///               Required. Object parameter array. Must have an even number of elements. You can supply a list of Object variables or expressions separated by commas, or a single-dimensional array of Object elements.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060007BB RID: 1979 RVA: 0x0003BB7C File Offset: 0x0003AB7C
		public static object Switch(params object[] VarExpr)
		{
			if (VarExpr == null)
			{
				return null;
			}
			int i = VarExpr.Length;
			int num = 0;
			if (i % 2 != 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"VarExpr"
				}));
			}
			checked
			{
				while (i > 0)
				{
					if (Conversions.ToBoolean(VarExpr[num]))
					{
						return VarExpr[num + 1];
					}
					num += 2;
					i -= 2;
				}
				return null;
			}
		}

		/// <summary>
		///               Deletes a section or key setting from an application's entry in the Windows registry. The My feature gives you greater productivity and performance in registry operations than the DeleteSetting function. For more information, see My.Computer.Registry Object.
		///           </summary>
		/// <param name="AppName">
		///               Required. String expression containing the name of the application or project to which the section or key setting applies.
		///           </param>
		/// <param name="Section">
		///               Required. String expression containing the name of the section from which the key setting is being deleted. If only <paramref name="AppName" /> and <paramref name="Section" /> are provided, the specified section is deleted along with all related key settings.
		///           </param>
		/// <param name="Key">
		///               Optional. String expression containing the name of the key setting being deleted.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060007BC RID: 1980 RVA: 0x0003BBD8 File Offset: 0x0003ABD8
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public static void DeleteSetting(string AppName, string Section = null, string Key = null)
		{
			RegistryKey registryKey = null;
			Interaction.CheckPathComponent(AppName);
			string text = Interaction.FormRegKey(AppName, Section);
			try
			{
				RegistryKey currentUser = Registry.CurrentUser;
				if (Information.IsNothing(Key) || Key.Length == 0)
				{
					currentUser.DeleteSubKeyTree(text);
				}
				else
				{
					registryKey = currentUser.OpenSubKey(text, true);
					if (registryKey == null)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
						{
							"Section"
						}));
					}
					registryKey.DeleteValue(Key);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
			}
		}

		/// <summary>
		///               Returns a list of key settings and their respective values (originally created with SaveSetting) from an application's entry in the Windows registry. Using the My feature gives you greater productivity and performance in registry operations than GetAllSettings. For more information, see My.Computer.Registry Object.
		///           </summary>
		/// <returns>
		///               Returns a list of key settings and their respective values (originally created with SaveSetting) from an application's entry in the Windows registry.
		///
		///               Using the My feature gives you greater productivity and performance in registry operations than GetAllSettings. For more information, see My.Computer.Registry Object.
		///           </returns>
		/// <param name="AppName">
		///               Required. String expression containing the name of the application or project whose key settings are requested.
		///           </param>
		/// <param name="Section">
		///               Required. String expression containing the name of the section whose key settings are requested. GetAllSettings returns an object that contains a two-dimensional array of strings. The strings contain all the key settings in the specified section, plus their corresponding values.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060007BD RID: 1981 RVA: 0x0003BC78 File Offset: 0x0003AC78
		public static string[,] GetAllSettings(string AppName, string Section)
		{
			Interaction.CheckPathComponent(AppName);
			Interaction.CheckPathComponent(Section);
			string name = Interaction.FormRegKey(AppName, Section);
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(name);
			if (registryKey == null)
			{
				return null;
			}
			string[,] result = null;
			checked
			{
				try
				{
					if (registryKey.ValueCount != 0)
					{
						string[] valueNames = registryKey.GetValueNames();
						int upperBound = valueNames.GetUpperBound(0);
						string[,] array = new string[upperBound + 1, 2];
						int num = 0;
						int num2 = upperBound;
						for (int i = num; i <= num2; i++)
						{
							string text = valueNames[i];
							array[i, 0] = text;
							object value = registryKey.GetValue(text);
							if (value != null && value is string)
							{
								array[i, 1] = value.ToString();
							}
						}
						result = array;
					}
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception ex4)
				{
				}
				finally
				{
					registryKey.Close();
				}
				return result;
			}
		}

		/// <summary>
		///               Returns a key setting value from an application's entry in the Windows registry. The My feature gives you greater productivity and performance in registry operations than GetAllSettings. For more information, see My.Computer.Registry Object.
		///           </summary>
		/// <returns>
		///               Returns a key setting value from an application's entry in the Windows registry.
		///
		///               The My feature gives you greater productivity and performance in registry operations than GetAllSettings. For more information, see My.Computer.Registry Object.
		///           </returns>
		/// <param name="AppName">
		///               Required. String expression containing the name of the application or project whose key setting is requested.
		///           </param>
		/// <param name="Section">
		///               Required. String expression containing the name of the section in which the key setting is found.
		///           </param>
		/// <param name="Key">
		///               Required. String expression containing the name of the key setting to return.
		///           </param>
		/// <param name="Default">
		///               Optional. Expression containing the value to return if no value is set in the <paramref name="Key" /> setting. If omitted, <paramref name="Default" /> is assumed to be a zero-length string ("").
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060007BE RID: 1982 RVA: 0x0003BD80 File Offset: 0x0003AD80
		public static string GetSetting(string AppName, string Section, string Key, string Default = "")
		{
			RegistryKey registryKey = null;
			Interaction.CheckPathComponent(AppName);
			Interaction.CheckPathComponent(Section);
			Interaction.CheckPathComponent(Key);
			if (Default == null)
			{
				Default = "";
			}
			string name = Interaction.FormRegKey(AppName, Section);
			object value;
			try
			{
				registryKey = Registry.CurrentUser.OpenSubKey(name);
				if (registryKey == null)
				{
					return Default;
				}
				value = registryKey.GetValue(Key, Default);
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
			}
			if (value == null)
			{
				return null;
			}
			if (value is string)
			{
				return (string)value;
			}
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
		}

		/// <summary>
		///               Saves or creates an application entry in the Windows registry. The My feature gives you greater productivity and performance in registry operations than SaveSetting. For more information, see My.Computer.Registry Object.
		///           </summary>
		/// <param name="AppName">
		///               Required. String expression containing the name of the application or project to which the setting applies.
		///           </param>
		/// <param name="Section">
		///               Required. String expression containing the name of the section in which the key setting is being saved.
		///           </param>
		/// <param name="Key">
		///               Required. String expression containing the name of the key setting being saved.
		///           </param>
		/// <param name="Setting">
		///               Required. Expression containing the value to which <paramref name="Key" /> is being set.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060007BF RID: 1983 RVA: 0x0003BE10 File Offset: 0x0003AE10
		public static void SaveSetting(string AppName, string Section, string Key, string Setting)
		{
			Interaction.CheckPathComponent(AppName);
			Interaction.CheckPathComponent(Section);
			Interaction.CheckPathComponent(Key);
			string text = Interaction.FormRegKey(AppName, Section);
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(text);
			if (registryKey == null)
			{
				throw new ArgumentException(Utils.GetResourceString("Interaction_ResKeyNotCreated1", new string[]
				{
					text
				}));
			}
			try
			{
				registryKey.SetValue(Key, Setting);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				registryKey.Close();
			}
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0003BE94 File Offset: 0x0003AE94
		private static string FormRegKey(string sApp, string sSect)
		{
			string result;
			if (Information.IsNothing(sApp) || sApp.Length == 0)
			{
				result = "Software\\VB and VBA Program Settings";
			}
			else if (Information.IsNothing(sSect) || sSect.Length == 0)
			{
				result = "Software\\VB and VBA Program Settings\\" + sApp;
			}
			else
			{
				result = "Software\\VB and VBA Program Settings\\" + sApp + "\\" + sSect;
			}
			return result;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0003BEEC File Offset: 0x0003AEEC
		private static void CheckPathComponent(string s)
		{
			if (s == null || s.Length == 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_PathNullOrEmpty"));
			}
		}

		/// <summary>
		///               Creates and returns a reference to a COM object. CreateObject cannot be used to create instances of classes in Visual Basic unless those classes are explicitly exposed as COM components.
		///           </summary>
		/// <returns>
		///               Creates and returns a reference to a COM object. CreateObject cannot be used to create instances of classes in Visual Basic unless those classes are explicitly exposed as COM components.
		///           </returns>
		/// <param name="ProgId">
		///               Required. String. The program ID of the object to create.
		///           </param>
		/// <param name="ServerName">
		///               Optional. String. The name of the network server where the object will be created. If <paramref name="ServerName" /> is an empty string (""), the local computer is used.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Read="COMPUTERNAME" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060007C2 RID: 1986 RVA: 0x0003BF0C File Offset: 0x0003AF0C
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public static object CreateObject(string ProgId, string ServerName = "")
		{
			if (ProgId.Length == 0)
			{
				throw ExceptionUtils.VbMakeException(429);
			}
			if (ServerName == null || ServerName.Length == 0)
			{
				ServerName = null;
			}
			else if (string.Compare(Environment.MachineName, ServerName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				ServerName = null;
			}
			object result;
			try
			{
				Type typeFromProgID;
				if (ServerName == null)
				{
					typeFromProgID = Type.GetTypeFromProgID(ProgId);
				}
				else
				{
					typeFromProgID = Type.GetTypeFromProgID(ProgId, ServerName, true);
				}
				result = Activator.CreateInstance(typeFromProgID);
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode == -2147023174)
				{
					throw ExceptionUtils.VbMakeException(462);
				}
				throw ExceptionUtils.VbMakeException(429);
			}
			catch (StackOverflowException ex2)
			{
				throw ex2;
			}
			catch (OutOfMemoryException ex3)
			{
				throw ex3;
			}
			catch (ThreadAbortException ex4)
			{
				throw ex4;
			}
			catch (Exception ex5)
			{
				throw ExceptionUtils.VbMakeException(429);
			}
			return result;
		}

		/// <summary>
		///               Returns a reference to an object provided by a COM component.
		///           </summary>
		/// <returns>
		///               Returns a reference to an object provided by a COM component.
		///           </returns>
		/// <param name="PathName">
		///               Optional. String. The full path and name of the file containing the object to retrieve. If <paramref name="PathName" /> is omitted, <paramref name="Class" /> is required.
		///           </param>
		/// <param name="Class">
		///               Required if <paramref name="PathName" /> is not supplied. String. A string representing the class of the object. The <paramref name="Class" /> argument has the following syntax and parts:
		///           <paramref name="appname" />.<paramref name="objecttype" />
		///               Parameter
		///
		///               Description
		///           <paramref name="appname" />
		///               Required. String. The name of the application providing the object.
		///           <paramref name="objecttype" />
		///               Required. String. The type or class of object to create.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060007C3 RID: 1987 RVA: 0x0003BFF0 File Offset: 0x0003AFF0
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public static object GetObject(string PathName = null, string Class = null)
		{
			if (Strings.Len(Class) == 0)
			{
				try
				{
					return Marshal.BindToMoniker(PathName);
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					throw ExceptionUtils.VbMakeException(429);
				}
			}
			if (PathName == null)
			{
				try
				{
					return Marshal.GetActiveObject(Class);
				}
				catch (StackOverflowException ex4)
				{
					throw ex4;
				}
				catch (OutOfMemoryException ex5)
				{
					throw ex5;
				}
				catch (ThreadAbortException ex6)
				{
					throw ex6;
				}
				catch (Exception)
				{
					throw ExceptionUtils.VbMakeException(429);
				}
			}
			if (Strings.Len(PathName) == 0)
			{
				try
				{
					Type typeFromProgID = Type.GetTypeFromProgID(Class);
					return Activator.CreateInstance(typeFromProgID);
				}
				catch (StackOverflowException ex7)
				{
					throw ex7;
				}
				catch (OutOfMemoryException ex8)
				{
					throw ex8;
				}
				catch (ThreadAbortException ex9)
				{
					throw ex9;
				}
				catch (Exception)
				{
					throw ExceptionUtils.VbMakeException(429);
				}
			}
			Interaction.IPersistFile persistFile;
			try
			{
				object activeObject = Marshal.GetActiveObject(Class);
				persistFile = (Interaction.IPersistFile)activeObject;
			}
			catch (StackOverflowException ex10)
			{
				throw ex10;
			}
			catch (OutOfMemoryException ex11)
			{
				throw ex11;
			}
			catch (ThreadAbortException ex12)
			{
				throw ex12;
			}
			catch (Exception)
			{
				throw ExceptionUtils.VbMakeException(432);
			}
			try
			{
				persistFile.Load(PathName, 0);
			}
			catch (StackOverflowException ex13)
			{
				throw ex13;
			}
			catch (OutOfMemoryException ex14)
			{
				throw ex14;
			}
			catch (ThreadAbortException ex15)
			{
				throw ex15;
			}
			catch (Exception)
			{
				throw ExceptionUtils.VbMakeException(429);
			}
			return persistFile;
		}

		/// <summary>
		///               Executes a method on an object, or sets or returns a property on an object.
		///           </summary>
		/// <returns>
		///               Executes a method on an object, or sets or returns a property on an object.
		///           </returns>
		/// <param name="ObjectRef">
		///               Required. Object. A pointer to the object exposing the property or method.
		///           </param>
		/// <param name="ProcName">
		///               Required. String. A string expression containing the name of the property or method on the object.
		///           </param>
		/// <param name="UseCallType">
		///               Required. An enumeration member of type CallType Enumeration representing the type of procedure being called. The value of CallType can be Method, Get, or Set.
		///           </param>
		/// <param name="Args">
		///               Optional. ParamArray. A parameter array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060007C4 RID: 1988 RVA: 0x0003C1D4 File Offset: 0x0003B1D4
		public static object CallByName(object ObjectRef, string ProcName, CallType UseCallType, params object[] Args)
		{
			switch (UseCallType)
			{
			case CallType.Method:
				return LateBinding.InternalLateCall(ObjectRef, null, ProcName, Args, null, null, false);
			case CallType.Get:
				return LateBinding.LateGet(ObjectRef, null, ProcName, Args, null, null);
			case CallType.Let:
			case CallType.Set:
			{
				Type type = null;
				LateBinding.InternalLateSet(ObjectRef, ref type, ProcName, Args, null, false, UseCallType);
				return null;
			}
			}
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
			{
				"CallType"
			}));
		}

		// Token: 0x04000614 RID: 1556
		private static SortedList m_SortedEnvList;

		// Token: 0x04000615 RID: 1557
		private static string m_CommandLine;

		// Token: 0x04000616 RID: 1558
		private static object m_EnvironSyncObject = new object();

		// Token: 0x020000D0 RID: 208
		private sealed class InputBoxHandler
		{
			// Token: 0x060007C5 RID: 1989 RVA: 0x0003C254 File Offset: 0x0003B254
			public InputBoxHandler(string Prompt, string Title, string DefaultResponse, int XPos, int YPos, IWin32Window ParentWindow)
			{
				this.m_Prompt = Prompt;
				this.m_Title = Title;
				this.m_DefaultResponse = DefaultResponse;
				this.m_XPos = XPos;
				this.m_YPos = YPos;
				this.m_ParentWindow = ParentWindow;
			}

			// Token: 0x060007C6 RID: 1990 RVA: 0x0003C28C File Offset: 0x0003B28C
			[STAThread]
			public void StartHere()
			{
				this.m_Result = Interaction.InternalInputBox(this.m_Prompt, this.m_Title, this.m_DefaultResponse, this.m_XPos, this.m_YPos, this.m_ParentWindow);
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0003C2C0 File Offset: 0x0003B2C0
			public string Result
			{
				get
				{
					return this.m_Result;
				}
			}

			// Token: 0x04000617 RID: 1559
			private string m_Prompt;

			// Token: 0x04000618 RID: 1560
			private string m_Title;

			// Token: 0x04000619 RID: 1561
			private string m_DefaultResponse;

			// Token: 0x0400061A RID: 1562
			private int m_XPos;

			// Token: 0x0400061B RID: 1563
			private int m_YPos;

			// Token: 0x0400061C RID: 1564
			private string m_Result;

			// Token: 0x0400061D RID: 1565
			private IWin32Window m_ParentWindow;
		}

		// Token: 0x020000D1 RID: 209
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("0000010B-0000-0000-C000-000000000046")]
		[ComVisible(true)]
		private interface IPersistFile
		{
			// Token: 0x060007C8 RID: 1992
			void GetClassID(ref Guid pClassID);

			// Token: 0x060007C9 RID: 1993
			void IsDirty();

			// Token: 0x060007CA RID: 1994
			void Load(string pszFileName, int dwMode);

			// Token: 0x060007CB RID: 1995
			void Save(string pszFileName, int fRemember);

			// Token: 0x060007CC RID: 1996
			void SaveCompleted(string pszFileName);

			// Token: 0x060007CD RID: 1997
			string GetCurFile();
		}
	}
}
