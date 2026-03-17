using LibrarieModele;
using System.Collections.Generic;
using System.Linq;

namespace NivelStocareDate
{
    public class AdministrareStudentiMemorie
    {
        private List<Student> studenti;

        public AdministrareStudentiMemorie()
        {
            studenti = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            student.IdStudent = GetNextIdStudent();
            studenti.Add(student);
        }

      
        /// Cerinta 6: Returneaza intreaga lista de studenti
  
        public List<Student> GetStudenti()
        {
            return studenti;
        }

        /// <summary>
        /// Cauta un student dupa ID
        /// </summary>
        public Student? GetStudent(int idStudent)
        {
            foreach (Student student in studenti)
            {
                if (student.IdStudent == idStudent)
                {
                    return student;
                }
            }

            return null;
        }

        /// <summary>
        /// TASK 2: Cauta un student dupa nume si prenume
        /// Returneaza primul student gasit
        /// </summary>
        public Student? GetStudent(string nume, string prenume)
        {
            if (string.IsNullOrWhiteSpace(nume) || string.IsNullOrWhiteSpace(prenume))
                return null;

            return studenti?.FirstOrDefault(student =>
                student.Nume.Equals(nume, StringComparison.OrdinalIgnoreCase) &&
                student.Prenume.Equals(prenume, StringComparison.OrdinalIgnoreCase)
            );
        }

        /// <summary>
        /// TASK 4: Cauta toti studentii cu un anumit nume
        /// Returneaza lista cu toti studentii gasiti
        /// </summary>
        public List<Student> GetStudentiByNume(string nume)
        {
            if (string.IsNullOrWhiteSpace(nume))
                return new List<Student>();

            return studenti
                .Where(student => student.Nume.Equals(nume, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// TASK 7: Modifica notele unui student
        /// Parametri: idStudent - ID-ul studentului, note - noul array de note
        /// Returneaza true daca modificarea s-a facut cu succes
        /// </summary>
        public bool ModificaNoteStudent(int idStudent, int[] note)
        {
            var student = GetStudent(idStudent);
            if (student == null)
                return false;

            if (note == null || note.Length == 0)
                return false;

            student.SetNote(note);
            return true;
        }

        public bool UpdateStudent(Student s)
        {
            throw new Exception("Optiunea UpdateStudent nu este implementata");
        }

        public int GetNextIdStudent()
        {
            if (studenti.Count == 0)
            {
                return 1;
            }

            return studenti.Last().IdStudent + 1;
        }
    }
}