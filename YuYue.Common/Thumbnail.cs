using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net;

namespace YuYue.Common
{
	// Token: 0x0200001F RID: 31
	public class Thumbnail
	{
		// Token: 0x06000116 RID: 278 RVA: 0x0000B64B File Offset: 0x0000984B
		public bool ThumbnailCallback()
		{
			return false;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000B650 File Offset: 0x00009850
		public Image GetImage(int Width, int Height)
		{
			Image.GetThumbnailImageAbort callback = new Image.GetThumbnailImageAbort(this.ThumbnailCallback);
			return this.srcImage.GetThumbnailImage(Width, Height, callback, IntPtr.Zero);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000B680 File Offset: 0x00009880
		public void SaveThumbnailImage(int Width, int Height)
		{
			string text2 = Path.GetExtension(this.srcFileName).ToLower();
			if (text2 == ".png")
			{
				this.SaveImage(Width, Height, ImageFormat.Png);
				return;
			}
			if (text2 == ".gif")
			{
				this.SaveImage(Width, Height, ImageFormat.Gif);
				return;
			}
			this.SaveImage(Width, Height, ImageFormat.Jpeg);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000B6E4 File Offset: 0x000098E4
		public void SaveImage(int Width, int Height, ImageFormat imgformat)
		{
			if ((imgformat != ImageFormat.Gif && this.srcImage.Width > Width) || this.srcImage.Height > Height)
			{
				Image.GetThumbnailImageAbort callback = new Image.GetThumbnailImageAbort(this.ThumbnailCallback);
				Image thumbnailImage = this.srcImage.GetThumbnailImage(Width, Height, callback, IntPtr.Zero);
				this.srcImage.Dispose();
				thumbnailImage.Save(this.srcFileName, imgformat);
				thumbnailImage.Dispose();
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000B754 File Offset: 0x00009954
		private static void SaveImage(Image image, string savePath, ImageCodecInfo ici)
		{
			EncoderParameters encoderParameters = new EncoderParameters(1);
			encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, 100L);
			image.Save(savePath, ici, encoderParameters);
			encoderParameters.Dispose();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000B78C File Offset: 0x0000998C
		private static ImageCodecInfo GetCodecInfo(string mimeType)
		{
			foreach (ImageCodecInfo imageCodecInfo in ImageCodecInfo.GetImageEncoders())
			{
				if (imageCodecInfo.MimeType == mimeType)
				{
					return imageCodecInfo;
				}
			}
			return null;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000B7C4 File Offset: 0x000099C4
		private static Size ResizeImage(int Width, int height, int maxWidth, int maxHeight)
		{
			if (maxWidth <= 0)
			{
				maxWidth = Width;
			}
			if (maxHeight <= 0)
			{
				maxHeight = height;
			}
			decimal num = maxWidth;
			decimal num2 = maxHeight;
			decimal num3 = num / num2;
			decimal num4 = Width;
			decimal num5 = height;
			int width;
			int height2;
			if (num4 > num || num5 > num2)
			{
				if (num4 / num5 > num3)
				{
					decimal num6 = num4 / num;
					width = Convert.ToInt32(num4 / num6);
					height2 = Convert.ToInt32(num5 / num6);
				}
				else
				{
					decimal num7 = num5 / num2;
					width = Convert.ToInt32(num4 / num7);
					height2 = Convert.ToInt32(num5 / num7);
				}
			}
			else
			{
				width = Width;
				height2 = height;
			}
			return new Size(width, height2);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000B88C File Offset: 0x00009A8C
		public static ImageFormat GetFormat(string name)
		{
			string a = name.Substring(name.LastIndexOf(".") + 1).ToLower();
			if (a == "jpg" || a == "jpeg")
			{
				return ImageFormat.Jpeg;
			}
			if (a == "bmp")
			{
				return ImageFormat.Bmp;
			}
			if (a == "png")
			{
				return ImageFormat.Png;
			}
			if (!(a == "gif"))
			{
				return ImageFormat.Jpeg;
			}
			return ImageFormat.Gif;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000B914 File Offset: 0x00009B14
		public static void MakeSquareImage(Image image, string newFileName, int newSize)
		{
			int width = image.Width;
			int height = image.Height;
			Bitmap bitmap = new Bitmap(newSize, newSize);
			try
			{
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.Clear(Color.Transparent);
				if (width < height)
				{
					graphics.DrawImage(image, new Rectangle(0, 0, newSize, newSize), new Rectangle(0, (height - width) / 2, width, width), GraphicsUnit.Pixel);
				}
				else
				{
					graphics.DrawImage(image, new Rectangle(0, 0, newSize, newSize), new Rectangle((width - height) / 2, 0, height, height), GraphicsUnit.Pixel);
				}
				Thumbnail.SaveImage(bitmap, newFileName, Thumbnail.GetCodecInfo("image/" + Thumbnail.GetFormat(newFileName).ToString().ToLower()));
			}
			finally
			{
				image.Dispose();
				bitmap.Dispose();
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000B9EC File Offset: 0x00009BEC
		public static void MakeSquareImage(string fileName, string newFileName, int newSize)
		{
			Thumbnail.MakeSquareImage(Image.FromFile(fileName), newFileName, newSize);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000B9FC File Offset: 0x00009BFC
		public static void MakeRemoteSquareImage(string url, string newFileName, int newSize)
		{
			Stream remoteImage = Thumbnail.GetRemoteImage(url);
			if (remoteImage != null)
			{
				Image image = Image.FromStream(remoteImage);
				remoteImage.Close();
				Thumbnail.MakeSquareImage(image, newFileName, newSize);
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000BA28 File Offset: 0x00009C28
		public static void MakeThumbnailImage(Image original, string newFileName, int maxWidth, int maxHeight)
		{
			Size newSize = Thumbnail.ResizeImage(original.Width, original.Height, maxWidth, maxHeight);
			Image image = new Bitmap(original, newSize);
			try
			{
				image.Save(newFileName, original.RawFormat);
			}
			finally
			{
				original.Dispose();
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000BA78 File Offset: 0x00009C78
		public static void MakeThumbnailImage(string fileName, string newFileName, int maxWidth, int maxHeight)
		{
			Thumbnail.MakeThumbnailImage(Image.FromStream(new MemoryStream(File.ReadAllBytes(fileName))), newFileName, maxWidth, maxHeight);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000BA94 File Offset: 0x00009C94
		public static void MakeThumbnailImage(string fileName, string newFileName, int Width, int height, string mode)
		{
			Image image = Image.FromFile(fileName);
			int num = Width;
			int num2 = height;
			int x = 0;
			int y = 0;
			int num3 = image.Width;
			int num4 = image.Height;
			if (!(mode == "HW"))
			{
				if (!(mode == "W"))
				{
					if (!(mode == "H"))
					{
						if (mode == "Cut")
						{
							if ((double)image.Width / (double)image.Height > (double)num / (double)num2)
							{
								num4 = image.Height;
								num3 = image.Height * num / num2;
								y = 0;
								x = (image.Width - num3) / 2;
							}
							else
							{
								num3 = image.Width;
								num4 = image.Width * height / num;
								x = 0;
								y = (image.Height - num4) / 2;
							}
						}
					}
					else
					{
						num = image.Width * height / image.Height;
					}
				}
				else
				{
					num2 = image.Height * Width / image.Width;
				}
			}
			else if ((double)image.Width / (double)image.Height > (double)num / (double)num2)
			{
				num3 = image.Width;
				num4 = image.Width * height / num;
				x = 0;
				y = (image.Height - num4) / 2;
			}
			else
			{
				num4 = image.Height;
				num3 = image.Height * num / num2;
				y = 0;
				x = (image.Width - num3) / 2;
			}
			Bitmap bitmap = new Bitmap(num, num2);
			try
			{
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.Clear(Color.White);
				graphics.DrawImage(image, new Rectangle(0, 0, num, num2), new Rectangle(x, y, num3, num4), GraphicsUnit.Pixel);
				Thumbnail.SaveImage(bitmap, newFileName, Thumbnail.GetCodecInfo("image/" + Thumbnail.GetFormat(newFileName).ToString().ToLower()));
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				image.Dispose();
				bitmap.Dispose();
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000BC90 File Offset: 0x00009E90
		public static bool MakeThumbnailImage(string fileName, string newFileName, int maxWidth, int maxHeight, int cropWidth, int cropHeight, int X, int Y)
		{
			Image image = Image.FromStream(new MemoryStream(File.ReadAllBytes(fileName)));
			Bitmap bitmap = new Bitmap(cropWidth, cropHeight);
			bool result;
			try
			{
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.Clear(Color.Transparent);
				graphics.DrawImage(image, new Rectangle(0, 0, cropWidth, cropHeight), X, Y, cropWidth, cropHeight, GraphicsUnit.Pixel);
				Thumbnail.SaveImage(new Bitmap(bitmap, maxWidth, maxHeight), newFileName, Thumbnail.GetCodecInfo("image/" + Thumbnail.GetFormat(newFileName).ToString().ToLower()));
				result = true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				image.Dispose();
				bitmap.Dispose();
			}
			return result;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000BD54 File Offset: 0x00009F54
		public static void MakeRemoteThumbnailImage(string url, string newFileName, int maxWidth, int maxHeight)
		{
			Stream remoteImage = Thumbnail.GetRemoteImage(url);
			if (remoteImage != null)
			{
				Image original = Image.FromStream(remoteImage);
				remoteImage.Close();
				Thumbnail.MakeThumbnailImage(original, newFileName, maxWidth, maxHeight);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000BD84 File Offset: 0x00009F84
		private static Stream GetRemoteImage(string url)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			httpWebRequest.Method = "GET";
			httpWebRequest.ContentLength = 0L;
			httpWebRequest.Timeout = 20000;
			Stream result;
			try
			{
				result = ((HttpWebResponse)httpWebRequest.GetResponse()).GetResponseStream();
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x04000066 RID: 102
		private Image srcImage;

		// Token: 0x04000067 RID: 103
		private string srcFileName;
	}
}
