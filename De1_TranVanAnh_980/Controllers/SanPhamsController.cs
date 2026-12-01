using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using De1_TranVanAnh_980.Models;

namespace De1_TranVanAnh_980.Controllers
{
    public class SanPhamsController : Controller
    {
        private static readonly HashSet<string> AllowedImageExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        };

        private TraiCayContext db = new TraiCayContext();

        // GET: SanPhams
        public ActionResult Index(string giaTimKiem)
        {
            var sanPhams = db.SanPhams.Include(s => s.HangSanXuat).AsQueryable();
            ViewBag.GiaTimKiem = giaTimKiem;

            if (!string.IsNullOrWhiteSpace(giaTimKiem))
            {
                string trimmed = giaTimKiem.Trim();
                decimal minPrice;
                if ((decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out minPrice) ||
                     decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out minPrice)) &&
                    minPrice >= 0)
                {
                    sanPhams = sanPhams.Where(s => s.DonGia >= minPrice);
                }
                else
                {
                    ViewBag.SearchError = "Giá tìm kiếm phải là số không âm hợp lệ.";
                }
            }

            return View(sanPhams.OrderBy(s => s.MaSP).ToList());
        }

        // GET: SanPhams/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            SanPham sanPham = db.SanPhams.Include(s => s.HangSanXuat).FirstOrDefault(s => s.MaSP == id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            return View(sanPham);
        }

        // GET: SanPhams/Create
        public ActionResult Create()
        {
            PopulateHangSanXuatDropDownList();
            return View();
        }

        // POST: SanPhams/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaSP,TenSP,SoLuong,DonGia,MaHang")] SanPham sanPham, HttpPostedFileBase ImageFile)
        {
            var uploadedFile = ImageFile ?? Request.Files["ImageFile"];

            NormalizeNumericModelErrors();

            if (ModelState.IsValidField("MaSP") && db.SanPhams.Any(s => s.MaSP == sanPham.MaSP))
            {
                ModelState.AddModelError("MaSP", "Mã sản phẩm đã tồn tại, vui lòng nhập mã khác.");
            }

            if (sanPham.MaHang.HasValue && !db.HangSanXuats.Any(h => h.MaHang == sanPham.MaHang.Value))
            {
                ModelState.AddModelError("MaHang", "Hãng sản xuất được chọn không tồn tại.");
            }

            ValidateUploadedImage(uploadedFile, isRequired: true);

            if (ModelState.IsValid)
            {
                string savedPath = null;
                try
                {
                    string fileName = SaveUploadedImage(uploadedFile, out savedPath);
                    sanPham.HinhAnh = fileName;

                    db.SanPhams.Add(sanPham);
                    db.SaveChanges();

                    TempData["Success"] = "Thêm mới sản phẩm thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    CleanupSavedFile(savedPath);
                    ViewBag.Error = "Lỗi khi thêm mới sản phẩm: " + ex.Message;
                }
            }

            PopulateHangSanXuatDropDownList(sanPham.MaHang);
            return View(sanPham);
        }

        // GET: SanPhams/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            SanPham sanPham = db.SanPhams.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            PopulateHangSanXuatDropDownList(sanPham.MaHang);
            return View(sanPham);
        }

        // POST: SanPhams/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaSP,TenSP,SoLuong,DonGia,HinhAnh,MaHang")] SanPham sanPham, HttpPostedFileBase ImageFile)
        {
            var uploadedFile = ImageFile ?? Request.Files["ImageFile"];

            NormalizeNumericModelErrors();

            if (sanPham.MaHang.HasValue && !db.HangSanXuats.Any(h => h.MaHang == sanPham.MaHang.Value))
            {
                ModelState.AddModelError("MaHang", "Hãng sản xuất được chọn không tồn tại.");
            }

            if (uploadedFile != null && uploadedFile.ContentLength > 0)
            {
                ValidateUploadedImage(uploadedFile, isRequired: false);
            }

            if (ModelState.IsValid)
            {
                string savedPath = null;
                try
                {
                    var existing = db.SanPhams.Find(sanPham.MaSP);
                    if (existing == null)
                    {
                        return HttpNotFound();
                    }

                    existing.TenSP = sanPham.TenSP;
                    existing.SoLuong = sanPham.SoLuong;
                    existing.DonGia = sanPham.DonGia;
                    existing.MaHang = sanPham.MaHang;

                    if (uploadedFile != null && uploadedFile.ContentLength > 0)
                    {
                        existing.HinhAnh = SaveUploadedImage(uploadedFile, out savedPath);
                    }

                    db.SaveChanges();
                    TempData["Success"] = "Cập nhật sản phẩm thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    CleanupSavedFile(savedPath);
                    ViewBag.Error = "Lỗi khi cập nhật sản phẩm: " + ex.Message;
                }
            }

            PopulateHangSanXuatDropDownList(sanPham.MaHang);
            return View(sanPham);
        }

        // GET: SanPhams/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            SanPham sanPham = db.SanPhams.Include(s => s.HangSanXuat).FirstOrDefault(s => s.MaSP == id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            return View(sanPham);
        }

        // POST: SanPhams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SanPham sanPham = db.SanPhams.Include(s => s.HangSanXuat).FirstOrDefault(s => s.MaSP == id);
            if (sanPham == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm cần xóa.";
                return RedirectToAction("Index");
            }

            try
            {
                db.SanPhams.Remove(sanPham);
                db.SaveChanges();
                TempData["Success"] = "Xóa sản phẩm thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Không thể xóa sản phẩm này. Chi tiết lỗi: " + ex.Message;
                return View("Delete", sanPham);
            }
        }

        // GET: SanPhams/ThongKe
        public ActionResult ThongKe()
        {
            var thongKe = db.HangSanXuats
                .Select(h => new ThongKeHangSXViewModel
                {
                    MaHang = h.MaHang,
                    TenHang = h.TenHang,
                    SoLuongSanPham = h.SanPhams.Count()
                })
                .OrderBy(x => x.TenHang)
                .ToList();

            return View(thongKe);
        }

        private void PopulateHangSanXuatDropDownList(object selectedHang = null)
        {
            ViewBag.MaHang = new SelectList(db.HangSanXuats.OrderBy(h => h.TenHang), "MaHang", "TenHang", selectedHang);
        }

        private void ValidateUploadedImage(HttpPostedFileBase uploadedFile, bool isRequired)
        {
            if (uploadedFile == null || uploadedFile.ContentLength <= 0)
            {
                if (isRequired)
                {
                    ModelState.AddModelError("HinhAnh", "Vui lòng chọn file hình ảnh cho sản phẩm.");
                }
                return;
            }

            string ext = Path.GetExtension(uploadedFile.FileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !AllowedImageExtensions.Contains(ext))
            {
                ModelState.AddModelError("HinhAnh", "Chỉ chấp nhận file ảnh có định dạng .jpg, .jpeg, .png, .gif hoặc .webp.");
            }
        }

        private string SaveUploadedImage(HttpPostedFileBase uploadedFile, out string savedPath)
        {
            string imagesDir = Server.MapPath("~/images");
            Directory.CreateDirectory(imagesDir);

            string rawName = Path.GetFileName(uploadedFile.FileName) ?? "image.jpg";
            string ext = (Path.GetExtension(rawName) ?? ".jpg").ToLowerInvariant();
            string baseName = Path.GetFileNameWithoutExtension(rawName);

            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                baseName = baseName.Replace(invalid, '_');
            }

            if (string.IsNullOrWhiteSpace(baseName))
            {
                baseName = "img";
            }

            string fileName = BuildBoundedFileName(baseName, ext, suffix: null);
            string fullPath = Path.Combine(imagesDir, fileName);

            if (System.IO.File.Exists(fullPath))
            {
                string uniqueSuffix = "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                fileName = BuildBoundedFileName(baseName, ext, uniqueSuffix);
                fullPath = Path.Combine(imagesDir, fileName);

                if (System.IO.File.Exists(fullPath))
                {
                    uniqueSuffix = "_" + Guid.NewGuid().ToString("N").Substring(0, 8);
                    fileName = BuildBoundedFileName(baseName, ext, uniqueSuffix);
                    fullPath = Path.Combine(imagesDir, fileName);
                }
            }

            uploadedFile.SaveAs(fullPath);
            savedPath = fullPath;
            return fileName;
        }

        private static string BuildBoundedFileName(string baseName, string ext, string suffix)
        {
            const int maxLength = 50;
            string effectiveSuffix = suffix ?? string.Empty;
            int maxBaseLength = Math.Max(1, maxLength - ext.Length - effectiveSuffix.Length);
            string trimmedBase = baseName.Length > maxBaseLength ? baseName.Substring(0, maxBaseLength) : baseName;
            return trimmedBase + effectiveSuffix + ext;
        }

        private static void CleanupSavedFile(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            try
            {
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }
            catch
            {
                // Best-effort cleanup only
            }
        }

        private void NormalizeNumericModelErrors()
        {
            ReplaceNonVietnameseError("MaSP", "Mã sản phẩm phải là số nguyên dương hợp lệ.");
            ReplaceNonVietnameseError("SoLuong", "Số lượng phải là số nguyên hợp lệ.");
            ReplaceNonVietnameseError("DonGia", "Đơn giá phải là số hợp lệ.");
            ReplaceNonVietnameseError("MaHang", "Vui lòng chọn hãng sản xuất hợp lệ.");
        }

        private void ReplaceNonVietnameseError(string key, string message)
        {
            ModelState state;
            if (!ModelState.TryGetValue(key, out state) || state.Errors.Count == 0)
            {
                return;
            }

            bool hasDefaultBindingError = state.Errors.Any(e =>
                !string.IsNullOrEmpty(e.ErrorMessage) &&
                (e.ErrorMessage.StartsWith("The value ", StringComparison.OrdinalIgnoreCase) ||
                 e.ErrorMessage.StartsWith("The field ", StringComparison.OrdinalIgnoreCase)));

            if (hasDefaultBindingError)
            {
                state.Errors.Clear();
                state.Errors.Add(message);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
