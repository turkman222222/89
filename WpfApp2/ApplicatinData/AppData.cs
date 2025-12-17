using System;
using System.IO;
using System.Windows;
using WpfApp2.ApplicatinData;

namespace WpfApp2
{
    public static class AppData
    {
        public static Users CurrentUser { get; set; }
        public static bool IsAdmin => CurrentUser?.RoleID == 1;
        public static bool IsManager => CurrentUser?.RoleID == 2;
        public static bool IsUser => CurrentUser?.RoleID == 3;
        public static bool IsGuest => CurrentUser == null || CurrentUser.RoleID == 4;

        // Для копирования изображений
        public static string CopyProductImage(string sourcePath)
        {
            try
            {
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");

                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(sourcePath);
                string destPath = Path.Combine(imagesFolder, fileName);

                File.Copy(sourcePath, destPath, true);
                return $"ProductImages/{fileName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
        }
    }
}