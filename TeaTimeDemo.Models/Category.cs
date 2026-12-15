using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace TeaTimeDemo.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(30)]  //本次新增部分 4-64
        //本次新增部分
        [DisplayName("類別名稱")]
        public string Name { get; set; }
        //本次新增部分
        [DisplayName("顯示順序")]
        [Range(1,200, ErrorMessage = "輸入錯誤!請輸入範圍1~200內")]  //本次新增部分 4-64
        public int DisplayOrder { get; set; }
    }
}
