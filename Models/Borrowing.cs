using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Laslo_Andrei_Lab2.Models
{
    public class Borrowing
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }


        // 🔹 Legătură cu membrul care a împrumutat cartea
        [Display(Name = "Member")]
        public int MemberID { get; set; }
        public Member Member { get; set; }

        // 🔹 Legătură cu cartea împrumutată
        [Display(Name = "Book")]
        public int BookID { get; set; }
        public Book Book { get; set; }

        // 🔹 Data la care se returnează cartea (poate fi null)
        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }
    }
}
