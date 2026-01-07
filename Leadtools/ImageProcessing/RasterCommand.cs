using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>The <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> class implements <see cref="T:Leadtools.ImageProcessing.IRasterCommand" /> and is the base class for all LEADTOOLS
	///       image processing commands. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> class is the base class for all LEADTOOLS image processing commands.</para>
	///   <para>This class contains functionality for dealing with running an image processing command, including progress status
	///       of the command.</para>
	/// </remarks>
	/// <example>
	///   <para>This example runs two image processing commands on an image showing the progress percentage.</para>
	///   <code lang="VB">        Public Sub RasterCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim rotatedFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_rotated.bmp")
	///    Dim flippedFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_flipped.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' flip the image
	///    Dim flip As FlipCommand = New FlipCommand(False)
	///    RunCommand(image, flip)
	///
	///    ' save the image
	///    codecs.Save(image, flippedFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' rotate the image by 45 degrees
	///    Dim rotate As RotateCommand = New RotateCommand()
	///    rotate.Angle = 45 * 100
	///    rotate.FillColor = RasterColor.FromKnownColor(RasterKnownColor.White)
	///    rotate.Flags = RotateCommandFlags.Resize
	///    RunCommand(image, rotate)
	///
	///    ' save the image
	///    codecs.Save(image, rotatedFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' clean up
	///    image.Dispose()
	/// End Sub
	///
	/// Private cancelAt50 As Boolean
	///
	/// Private Sub RunCommand(ByVal image As RasterImage, ByVal command As IRasterCommand)
	///    ' subscribe to the progress event of the command
	///    AddHandler command.Progress, AddressOf command_Progress
	///
	///    ' if this is a flip command, we want to stop at 50 percent
	///    cancelAt50 = TypeOf command Is FlipCommand
	///
	///    ' run the command
	///    command.Run(image)
	///
	///    RemoveHandler command.Progress, AddressOf command_Progress
	/// End Sub
	///
	/// Private Sub command_Progress(ByVal sender As Object, ByVal e As RasterCommandProgressEventArgs)
	///    ' show the percentage
	///    Console.WriteLine(e.Percent)
	///
	///    ' check if we need to cancel the command at 50%
	///    If e.Percent = 50 AndAlso cancelAt50 Then
	///       e.Cancel = True
	///    End If
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string rotatedFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_rotated.bmp");
	///    string flippedFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_flipped.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // flip the image
	///    FlipCommand flip = new FlipCommand(false);
	///    RunCommand(image, flip);
	///
	///    // save the image
	///    codecs.Save(image, flippedFileName, RasterImageFormat.Bmp, 24);
	///
	///    // rotate the image by 45 degrees
	///    RotateCommand rotate = new RotateCommand();
	///    rotate.Angle = 45 * 100;
	///    rotate.FillColor = RasterColor.FromKnownColor(RasterKnownColor.White);
	///    rotate.Flags = RotateCommandFlags.Resize;
	///    RunCommand(image, rotate);
	///
	///    // save the image
	///    codecs.Save(image, rotatedFileName, RasterImageFormat.Bmp, 24);
	///
	///    // clean up
	///    image.Dispose();
	/// }
	///
	/// bool cancelAt50;
	///
	/// void RunCommand(RasterImage image, IRasterCommand command)
	/// {
	///    // subscribe to the progress event of the command
	///    command.Progress += new EventHandler&lt;RasterCommandProgressEventArgs&gt;(command_Progress);
	///
	///    // if this is a flip command, we want to stop at 50 percent
	///    cancelAt50 = command is FlipCommand;
	///
	///    // run the command
	///    command.Run(image);
	///
	///    command.Progress -= new EventHandler&lt;RasterCommandProgressEventArgs&gt;(command_Progress);
	/// }
	///
	/// void command_Progress(object sender, RasterCommandProgressEventArgs e)
	/// {
	///    // show the percentage
	///    Console.WriteLine(e.Percent);
	///
	///    // check if we need to cancel the command at 50%
	///    if(e.Percent == 50 &amp;&amp; cancelAt50)
	///       e.Cancel = true;
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterCommandExample(RasterImage image, Stream flippedStream, Stream rotatedStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // flip the image
	///    FlipCommand flip = new FlipCommand(false);
	///    RunCommand(image, flip);
	///
	///    // save the image
	///    codecs.Save(image, flippedStream, RasterImageFormat.Png, 24);
	///
	///    // rotate the image by 45 degrees
	///    RotateCommand rotate = new RotateCommand();
	///    rotate.Angle = 45 * 100;
	///    rotate.FillColor = RasterColorConverter.FromColor(Colors.White);
	///    rotate.Flags = RotateCommandFlags.Resize;
	///    RunCommand(image, rotate);
	///
	///    // save the image
	///    codecs.Save(image, rotatedStream, RasterImageFormat.Png, 24);
	///
	///    // clean up
	///    image.Dispose();
	/// }
	///
	/// bool cancelAt50;
	///
	/// void RunCommand(RasterImage image, IRasterCommand command)
	/// {
	///    // subscribe to the progress event of the command
	///    command.Progress += new EventHandler&lt;RasterCommandProgressEventArgs&gt;(command_Progress);
	///
	///    // if this is a flip command, we want to stop at 50 percent
	///    cancelAt50 = command is FlipCommand;
	///
	///    // run the command
	///    command.Run(image);
	///
	///    command.Progress -= new EventHandler&lt;RasterCommandProgressEventArgs&gt;(command_Progress);
	/// }
	///
	/// void command_Progress(object sender, RasterCommandProgressEventArgs e)
	/// {
	///    // show the percentage
	///    Debug.WriteLine(e.Percent);
	///
	///    // check if we need to cancel the command at 50%
	///    if(e.Percent == 50 &amp;&amp; cancelAt50)
	///       e.Cancel = true;
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterCommandExample(ByVal image As RasterImage, ByVal flippedStream As Stream, ByVal rotatedStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' flip the image
	///    Dim flip As FlipCommand = New FlipCommand(False)
	///    RunCommand(image, flip)
	///
	///    ' save the image
	///    codecs.Save(image, flippedStream, RasterImageFormat.Png, 24)
	///
	///    ' rotate the image by 45 degrees
	///    Dim rotate As RotateCommand = New RotateCommand()
	///    rotate.Angle = 45 * 100
	///    rotate.FillColor = RasterColorConverter.FromColor(Colors.White)
	///    rotate.Flags = RotateCommandFlags.Resize
	///    RunCommand(image, rotate)
	///
	///    ' save the image
	///    codecs.Save(image, rotatedStream, RasterImageFormat.Png, 24)
	///
	///    ' clean up
	///    image.Dispose()
	/// End Sub
	///
	/// Private cancelAt50 As Boolean
	///
	/// Private Sub RunCommand(ByVal image As RasterImage, ByVal command As IRasterCommand)
	///    ' subscribe to the progress event of the command
	///    AddHandler command.Progress, AddressOf command_Progress
	///
	///    ' if this is a flip command, we want to stop at 50 percent
	///    cancelAt50 = TypeOf command Is FlipCommand
	///
	///    ' run the command
	///    command.Run(image)
	///
	///    RemoveHandler command.Progress, AddressOf command_Progress
	/// End Sub
	///
	/// Private Sub command_Progress(ByVal sender As Object, ByVal e As RasterCommandProgressEventArgs)
	///    ' show the percentage
	///    Debug.WriteLine(e.Percent)
	///
	///    ' check if we need to cancel the command at 50%
	///    If e.Percent = 50 AndAlso cancelAt50 Then
	///       e.Cancel = True
	///    End If
	/// End Sub</code>
	/// </example>
	// Token: 0x02000263 RID: 611
	public abstract class RasterCommand : IRasterCommand
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060008AE RID: 2222 RVA: 0x00006B30 File Offset: 0x00005F30
		// (remove) Token: 0x060008AF RID: 2223 RVA: 0x00006B54 File Offset: 0x00005F54
		private event EventHandler<RasterCommandProgressEventArgs> _progress
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler<RasterCommandProgressEventArgs>)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler<RasterCommandProgressEventArgs>)Delegate.Remove(this.a, value);
			}
		}

		/// <summary>Implements <see cref="E:Leadtools.ImageProcessing.IRasterCommand.Progress" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///       The <see cref="E:Leadtools.ImageProcessing.RasterCommand.Progress" /> event is fired when the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method. <see cref="T:Leadtools.ImageProcessing.RasterCommandProgressEventArgs" /> provides data
		///       on the current progress of the image processing command.  You can use this data to provide visual feedback to the user.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" />.
		///       </example>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060008B1 RID: 2225 RVA: 0x00018264 File Offset: 0x00017664
		// (remove) Token: 0x060008B2 RID: 2226 RVA: 0x00018288 File Offset: 0x00017688
		public virtual event EventHandler<RasterCommandProgressEventArgs> Progress
		{
			add
			{
				this._progress += value;
				this.a++;
			}
			remove
			{
				this._progress -= value;
				this.a--;
			}
		}

		/// <summary>Determines if the command object has a progress event handler set. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the command object has a progress event handler set; otherwise, false.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" />.
		///       </example>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x000182AC File Offset: 0x000176AC
		[Browsable(false)]
		public bool HasProgress
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return ((this.a > 0) ? 1 : 0) != 0;
			}
		}

		/// <summary>Implements <see cref="M:Leadtools.ImageProcessing.IRasterCommand.OnProgress(Leadtools.ImageProcessing.RasterCommandProgressEventArgs)" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="e">A <see cref="T:Leadtools.ImageProcessing.RasterCommandProgressEventArgs" /> that contains the event data. </param>
		/// <remarks>
		///       This method is used internally by the LEADTOOLS image processing infrastructure.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" />.
		///       </example>
		// Token: 0x060008B5 RID: 2229 RVA: 0x000182C4 File Offset: 0x000176C4
		public virtual void OnProgress(RasterCommandProgressEventArgs e)
		{
			EventHandler<RasterCommandProgressEventArgs> eventHandler = this.a;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <exclude />
		// Token: 0x060008B6 RID: 2230 RVA: 0x00003FE4 File Offset: 0x000033E4
		protected virtual int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			return 0;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00003FE4 File Offset: 0x000033E4
		internal virtual bool UseCopyStatusCallback
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return false;
			}
		}

		/// <summary>Implements <see cref="M:Leadtools.ImageProcessing.IRasterCommand.Run(Leadtools.RasterImage)" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="image">The image on which the image processing command should be performed.</param>
		/// <returns>
		///   <see cref="T:Leadtools.RasterImageChangedFlags" /> flags which indicate the changes made to the specified
		///       image.</returns>
		/// <remarks>
		///   <para>Call this method to start the image processing command.</para>
		///   <para>Each derived class must override this method to provide the actual image processing algorithm.</para>
		/// </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" />.
		///       </example>
		// Token: 0x060008B8 RID: 2232 RVA: 0x000182E4 File Offset: 0x000176E4
		public unsafe virtual RasterImageChangedFlags Run(RasterImage image)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			RasterImageChangedFlags rasterImageChangedFlags = RasterImageChangedFlags.None;
			method system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Int32,System.Void*) = 0L;
			void* ptr = null;
			bool flag = false;
			RasterCommandThunk value = ((IntPtr)GCHandle.Alloc(this)).ToPointer();
			RasterImageChangedFlags result;
			try
			{
				if (((this.a > 0) ? 1 : 0) != 0)
				{
					flag = true;
					if (!this.UseCopyStatusCallback)
					{
						<Module>.L_SetStatusCallBack(<Module>.__unep@?StatusCallback@RasterCommandThunk@ImageProcessing@Leadtools@@$$FSAHHPEAX@Z, (void*)(&value), &system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Int32,System.Void*), &ptr);
					}
					else
					{
						<Module>.L_SetCopyStatusCallBack(<Module>.__unep@?StatusCallback@RasterCommandThunk@ImageProcessing@Leadtools@@$$FSAHHPEAX@Z, (void*)(&value), &system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Int32,System.Void*), &ptr);
					}
				}
				_BITMAPHANDLE* value2 = (_BITMAPHANDLE*)image.CurrentBitmapHandle.ToPointer();
				image.DisableEvents();
				try
				{
					IntPtr bitmap = new IntPtr((void*)value2);
					int num = this.RunCommand(image, bitmap, ref rasterImageChangedFlags);
					if (num != 1 && num != 2 && num != -100)
					{
						RasterException.CheckErrorCode(num);
					}
				}
				finally
				{
					if (flag)
					{
						if (!this.UseCopyStatusCallback)
						{
							<Module>.L_SetStatusCallBack(system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Int32,System.Void*), ptr, null, null);
						}
						else
						{
							<Module>.L_SetCopyStatusCallBack(system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Int32,System.Void*), ptr, null, null);
						}
					}
					image.UpdateCurrentBitmapHandle();
					image.EnableEvents();
					if (rasterImageChangedFlags != RasterImageChangedFlags.None)
					{
						image.OnChanged(new RasterImageChangedEventArgs(rasterImageChangedFlags));
					}
				}
				result = rasterImageChangedFlags;
			}
			catch
			{
				<Module>.___CxxCallUnwindDtor(ldftn(Leadtools.ImageProcessing.RasterCommandThunk.{dtor}), (void*)(&value));
				throw;
			}
			IntPtr value3 = new IntPtr(value);
			((GCHandle)value3).Free();
			return result;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00018440 File Offset: 0x00017840
		internal int DoProgress(int percent)
		{
			int num = 1;
			if (((this.a > 0) ? 1 : 0) != 0)
			{
				RasterCommandProgressEventArgs rasterCommandProgressEventArgs = new RasterCommandProgressEventArgs(percent);
				this.raise_Progress(this, rasterCommandProgressEventArgs);
				num = (rasterCommandProgressEventArgs.Cancel ? -100 : num);
			}
			return num;
		}

		// Token: 0x04000847 RID: 2119
		private EventHandler<RasterCommandProgressEventArgs> a;

		// Token: 0x04000848 RID: 2120
		private int a;
	}
}
