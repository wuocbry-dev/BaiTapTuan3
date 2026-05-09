namespace BaiTapTuan3.Models
{
    // Lưu tạm danh sách sinh viên đã đăng ký trong bộ nhớ.
    // Khi chạy lại ứng dụng, dữ liệu sẽ được reset.
    public static class RegistrationStore
    {
        private static readonly List<StudentRegistration> Students = new();
        private static readonly object LockObject = new();

        public static void Add(StudentRegistration student)
        {
            lock (LockObject)
            {
                Students.Add(student);
            }
        }

        public static int CountByMajor(string major)
        {
            lock (LockObject)
            {
                return Students.Count(s => s.ChuyenNganh == major);
            }
        }
    }
}
