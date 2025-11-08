using System;


namespace SEMANA_12
{
    internal class ESTUDIANTES
    {
        byte[] edades = new byte[0];
        int pos = 0;

        public void Registrar()
        {
            byte ed;
            while (true)
            {
                Console.Write("\nIngrese edad:");
                if (byte.TryParse(Console.ReadLine(), out ed) & ed >= 14 && ed <= 120) break;
                else Console.WriteLine("Edad invalida, intente de nuevo!\n");
            }

            Array.Resize(ref edades, edades.Length + 1);
            edades[pos] = ed;
            pos++;
            Console.WriteLine("\nEdad registrada exitosamente!");
        }
        public void Mostrar()
        {
            for (int i = 0; i < edades.Length; i++)
            {
                Console.WriteLine(i + "\t" + edades[i] + "\n");
            }
        }

        public void Eliminar()
        {
            int indice = -1;
          Console.WriteLine("\nIngrese la edad a eliminar:!");
          byte ed = byte.Parse (Console.ReadLine());

            for (int i = 0; i < edades.Length; i++)
            {
                if (edades[i] == ed)
                    indice = i;
            } 
            if (indice != -1)
            {
                for (int i = indice; i < edades.Length - 1; i++)
                {
                    edades[i] = edades[i + 1];
                }
                Array.Resize(ref edades, edades.Length - 1);
                pos--;
                Console.WriteLine("\nEdad eliminada exitosamente!");
            }
            else
            {
                Console.WriteLine("\nEdad no encontrada!");
            }
        }
    }
}
