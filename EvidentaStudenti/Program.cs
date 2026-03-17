using LibrarieModele;
using NivelStocareDate;

namespace EvidentaStudenti
{
    class Program
    {
        public static void Main()
        {
            AdministrareStudentiMemorie adminStudenti = new AdministrareStudentiMemorie();
            Student? studentNou = null;
            string optiune;

            // acest apel ajuta la obtinerea numarului de studenti inca de la inceputul executiei
            // astfel incat o eventuala adaugare sa atribuie un IdStudent corect noului student
            List<Student> studenti = adminStudenti.GetStudenti();

            do
            {
                Console.WriteLine("\n=== MENIU PRINCIPAL ===");
                Console.WriteLine("C. Citire informatii student de la tastatura");
                Console.WriteLine("I. Afisarea informatiilor despre ultimul student introdus");
                Console.WriteLine("A. Afisare studenti din lista");
                Console.WriteLine("Z. Afisare studenti fara note din lista");
                Console.WriteLine("S. Salvare student in lista");
                Console.WriteLine("F. Cauta student dupa nume si prenume");
                Console.WriteLine("N. Cauta studenti dupa nume");
                Console.WriteLine("M. Modifica nota student");
                Console.WriteLine("X. Inchidere program");

                Console.WriteLine("\nAlegeti o optiune: ");
                optiune = Console.ReadLine()?.ToUpper() ?? string.Empty;

                switch (optiune)
                {
                    case "C":
                        studentNou = CitireStudentTastatura();
                        break;

                    case "I":
                        AfisareStudent(studentNou);
                        break;

                    case "A":
                        AfisareStudenti(studenti);
                        break;

                    case "Z":
                        AfisareStudentiFaraNote(studenti);
                        break;

                    case "S":
                        if (studentNou != null)
                        {
                            adminStudenti.AddStudent(studentNou);
                            Console.WriteLine("Student salvat cu succes.");
                            studentNou = null;
                        }
                        else
                        {
                            Console.WriteLine("Eroare: Studentul nu a fost initializat. Folositi optiunea 'C' mai intai.");
                        }
                        break;

                    case "F":
                        CautaStudentDupaNumePrenume(adminStudenti);
                        break;

                    case "N":
                        CautaStudentiDupaNume(adminStudenti);
                        break;

                    case "M":
                        ModificaNoteStudent(adminStudenti);
                        break;

                    case "X":
                        Console.WriteLine("Aplicatia va fi inchisa.");
                        return;

                    default:
                        Console.WriteLine("Optiune inexistenta. Va rugam incercati din nou.");
                        break;
                }

            } while (optiune.ToUpper() != "X");

            Console.ReadKey();
        }

        public static Student CitireStudentTastatura()
        {
            Console.WriteLine("\n=== CITIRE STUDENT ===");

            // Validare nume
            string nume;
            do
            {
                Console.WriteLine("Introduceti numele:");
                nume = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(nume))
                    Console.WriteLine("Eroare: Numele nu poate fi gol.");
            } while (string.IsNullOrWhiteSpace(nume));

            // Validare prenume
            string prenume;
            do
            {
                Console.WriteLine("Introduceti prenumele:");
                prenume = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(prenume))
                    Console.WriteLine("Eroare: Prenumele nu poate fi gol.");
            } while (string.IsNullOrWhiteSpace(prenume));

            Student student = new Student(0, nume, prenume);

            // Validare numar de note
            int nrNote;
            do
            {
                Console.WriteLine("Introduceti numarul de note:");
                if (!int.TryParse(Console.ReadLine(), out nrNote) || nrNote < 0)
                {
                    Console.WriteLine("Eroare: Introduceti un numar valid (>= 0).");
                    nrNote = -1;
                }
            } while (nrNote < 0);

            int[] note = new int[nrNote];
            for (int i = 0; i < nrNote; i++)
            {
                bool validNota = false;
                while (!validNota)
                {
                    Console.Write($"Nota {i + 1}: ");
                    if (int.TryParse(Console.ReadLine(), out int nota))
                    {
                        if (nota >= 0 && nota <= 10)
                        {
                            note[i] = nota;
                            validNota = true;
                        }
                        else
                        {
                            Console.WriteLine("Eroare: Nota trebuie sa fie intre 0 si 10.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Eroare: Introduceti un numar valid.");
                    }
                }
            }
            student.SetNote(note);

            return student;
        }

        public static void AfisareStudent(Student? student)
        {
            if (student == null)
            {
                Console.WriteLine("Eroare: Niciun student nu a fost citit. Folositi optiunea 'C' mai intai.");
                return;
            }
            Console.WriteLine("\n=== INFORMATII STUDENT ===");
            Console.WriteLine(student.Info());
        }

        public static void AfisareStudenti(List<Student> studenti)
        {
            if (studenti == null || studenti.Count == 0)
            {
                Console.WriteLine("Lista de studenti este goala.");
                return;
            }

            Console.WriteLine("\n=== LISTA STUDENTI ===");
            foreach (Student student in studenti)
            {
                Console.WriteLine(student.Info());
            }
        }

        public static void AfisareStudentiFaraNote(List<Student> studenti)
        {
            if (studenti == null || studenti.Count == 0)
            {
                Console.WriteLine("Lista de studenti este goala.");
                return;
            }

            Console.WriteLine("\n=== STUDENTI FARA NOTE ===");

            var studentiSelectati = studenti
                                    .Where(student => student.GetNote().Length < 2)
                                    .ToList();

            if (studentiSelectati.Count == 0)
            {
                Console.WriteLine("Toti studentii au cel putin 2 note.");
                return;
            }

            foreach (Student student in studentiSelectati)
            {
                Console.WriteLine(student.Info());
            }
        }

        
        /// Cerinta 2 & 3: Cauta si afiseaza un student dupa nume si prenume
        /// Opțiunea F din meniu

        public static void CautaStudentDupaNumePrenume(AdministrareStudentiMemorie adminStudenti)
        {
            Console.WriteLine("\n=== CAUTARE STUDENT DUPA NUME SI PRENUME (F) ===");

            Console.WriteLine("Introduceti numele:");
            string nume = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.WriteLine("Introduceti prenumele:");
            string prenume = Console.ReadLine()?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nume) || string.IsNullOrWhiteSpace(prenume))
            {
                Console.WriteLine("Eroare: Nume si prenume nu pot fi goale.");
                return;
            }

            Student? studentGasit = adminStudenti.GetStudent(nume, prenume);

            if (studentGasit != null)
            {
                Console.WriteLine("\n=== STUDENT GASIT ===");
                Console.WriteLine(studentGasit.Info());
            }
            else
            {
                Console.WriteLine($"Nici un student cu numele '{nume}' si prenumele '{prenume}' nu a fost gasit.");
            }
        }

      
        /// Cerinta 4 & 5: Cauta si afiseaza toti studentii cu un anumit nume
        /// Opțiunea N din meniu
       
        public static void CautaStudentiDupaNume(AdministrareStudentiMemorie adminStudenti)
        {
            Console.WriteLine("\n=== CAUTARE STUDENTI DUPA NUME (N) ===");

            Console.WriteLine("Introduceti numele:");
            string nume = Console.ReadLine()?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nume))
            {
                Console.WriteLine("Eroare: Numele nu poate fi gol.");
                return;
            }

            List<Student> studentiGasiti = adminStudenti.GetStudentiByNume(nume);

            if (studentiGasiti.Count > 0)
            {
                Console.WriteLine($"\n=== STUDENTI GASITI CU NUMELE '{nume}' ({studentiGasiti.Count}) ===");
                foreach (Student student in studentiGasiti)
                {
                    Console.WriteLine(student.Info());
                }
            }
            else
            {
                Console.WriteLine($"Nici un student cu numele '{nume}' nu a fost gasit.");
            }
        }

      
        /// Cerinta 7 & 8: Modifica notele unui student
        /// Opțiunea M din meniu
      
        public static void ModificaNoteStudent(AdministrareStudentiMemorie adminStudenti)
        {
            Console.WriteLine("\n=== MODIFICA NOTA STUDENT (M) ===");

            // Afisare toti studentii
            var studenti = adminStudenti.GetStudenti();
            if (studenti.Count == 0)
            {
                Console.WriteLine("Nu exista studenti in lista.");
                return;
            }

            Console.WriteLine("\nStudentii disponibili:");
            foreach (Student s in studenti)
            {
                Console.WriteLine(s.Info());
            }

            Console.WriteLine("\nIntroduceti ID-ul studentului:");
            if (!int.TryParse(Console.ReadLine(), out int idStudent))
            {
                Console.WriteLine("Eroare: ID-ul trebuie sa fie un numar.");
                return;
            }

            Student? student = adminStudenti.GetStudent(idStudent);
            if (student == null)
            {
                Console.WriteLine($"Nici un student cu ID-ul {idStudent} nu a fost gasit.");
                return;
            }

            Console.WriteLine($"\nStudent gasit: {student.Info()}");

            Console.WriteLine("Introduceti numarul de note noi:");
            if (!int.TryParse(Console.ReadLine(), out int nrNote) || nrNote < 0)
            {
                Console.WriteLine("Eroare: Introduceti un numar valid (>= 0).");
                return;
            }

            int[] noteNoi = new int[nrNote];
            for (int i = 0; i < nrNote; i++)
            {
                bool validNota = false;
                while (!validNota)
                {
                    Console.Write($"Nota {i + 1}: ");
                    if (int.TryParse(Console.ReadLine(), out int nota))
                    {
                        if (nota >= 0 && nota <= 10)
                        {
                            noteNoi[i] = nota;
                            validNota = true;
                        }
                        else
                        {
                            Console.WriteLine("Eroare: Nota trebuie sa fie intre 0 si 10.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Eroare: Introduceti un numar valid.");
                    }
                }
            }

            if (adminStudenti.ModificaNoteStudent(idStudent, noteNoi))
            {
                Console.WriteLine("Notele au fost modificate cu succes.");
                Console.WriteLine($"Student actualizat: {student.Info()}");
            }
            else
            {
                Console.WriteLine("Eroare la modificarea notelor.");
            }
        }
    }
}