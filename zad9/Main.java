import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.FileReader;
import java.io.FileWriter;
import java.io.IOException;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;



void main() {



            String nazwaPliku = "dane_logowania.txt";
            String plikWyjsciowy = "raport_fail.txt";

            List<Log> nieudaneLogowania = new ArrayList<>();
            Map<String, Integer> licznikFail = new HashMap<>();

            int linieLacznie = 0;
            int licznikOk = 0;
            int licznikFailTotal = 0;

            try (BufferedReader br = new BufferedReader(new FileReader(nazwaPliku))) {
                String linia;
                while ((linia = br.readLine()) != null) {
                    if (linia.trim().isEmpty()) {
                        continue;
                    }

                    linieLacznie++;
                    String[] czesci = linia.split(";");

                    if (czesci.length != 4) {
                        System.out.println("Ostrzeżenie: pominięto linię o błędnym formacie: " + linia);
                        continue;
                    }

                    String data = czesci[0].trim();
                    String godzina = czesci[1].trim();
                    String login = czesci[2].trim();
                    String status = czesci[3].trim();

                    if ("OK".equals(status)) {
                        licznikOk++;
                    } else if ("FAIL".equals(status)) {
                        licznikFailTotal++;
                        Log log = new Log(data, godzina, login);
                        nieudaneLogowania.add(log);
                        licznikFail.put(login, licznikFail.getOrDefault(login, 0) + 1);
                    }
                }
            } catch (IOException e) {
                System.out.println("Błąd: Nie można otworzyć pliku " + nazwaPliku);
                return;
            }

            System.out.println("Nieudane logowania – " + nieudaneLogowania.size() + " rekordów:");
            System.out.println();
            System.out.format("%-10s | %-7s | %-13s | %s\n", "Data", "Godzina", "Login", "Token");
            System.out.println("-----------|---------|---------------|-------------------");
            for (Log log : nieudaneLogowania) {
                System.out.println(log.formatujDoRaportu());
            }
            System.out.println("...");
            System.out.println();

            System.out.println("=== POWTARZAJACE SIE PROBY ===");
            List<Map.Entry<String, Integer>> posortowaneProby = new ArrayList<>(licznikFail.entrySet());
            posortowaneProby.sort((e1, e2) -> e2.getValue().compareTo(e1.getValue()));

            for (Map.Entry<String, Integer> wpis : posortowaneProby) {
                if (wpis.getValue() > 1) {
                    System.out.format("  %-15s – %d proby\n", wpis.getKey(), wpis.getValue());
                }
            }
            System.out.println();

            System.out.println("=== POZA GODZINAMI PRACY ===");
            for (Log log : nieudaneLogowania) {
                if (log.czyPozaGodzinamiPracy()) {
                    System.out.format("  %s | %s | %s | %s\n", log.getData(), log.getGodzina(), log.getLogin(), log.getToken());
                }
            }
            System.out.println();

            System.out.println("=== PODSUMOWANIE ===");
            double procOk = linieLacznie > 0 ? (double) licznikOk / linieLacznie * 100 : 0;
            double procFail = linieLacznie > 0 ? (double) licznikFailTotal / linieLacznie * 100 : 0;
            System.out.format("  Lacznie: %d | OK: %d (%.0f%%) | FAIL: %d (%.0f%%)\n",
                    linieLacznie, licznikOk, procOk, licznikFailTotal, procFail);

            try (BufferedWriter bw = new BufferedWriter(new FileWriter(plikWyjsciowy))) {
                for (Log log : nieudaneLogowania) {
                    bw.write(String.format("%s;%s;%s;FAIL\n", log.getData(), log.getGodzina(), log.getLogin()));
                }
            } catch (IOException e) {
                System.out.println("Błąd podczas eksportu do pliku " + plikWyjsciowy);
            }
        }




