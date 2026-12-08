"""Show changes in the same SQLite table used by the running web app."""

from contextlib import closing
from pathlib import Path
import sqlite3
import time


def main():
    database = Path(__file__).resolve().parents[1] / "App_Data" / "eduska.db"
    if not database.is_file():
        raise SystemExit("Veritabanı bulunamadı. Önce Eduşka'yı çalıştırın.")

    print(f"SQLite: {database}", flush=True)
    previous = None
    with closing(sqlite3.connect(f"{database.as_uri()}?mode=ro", uri=True)) as connection:
        while True:
            rows = connection.execute(
                "SELECT Id, Title, CourseTitle, WeeklyHours, date(TargetDate), Note "
                "FROM StudyGoals ORDER BY Id"
            ).fetchall()
            if rows != previous:
                print(f"\nStudyGoals — {len(rows)} kayıt")
                print("ID | Hedef | Eğitim | Saat/hafta | Tarih | Not")
                for row in rows:
                    print(" | ".join("" if value is None else str(value) for value in row))
                print(flush=True)
                previous = rows
            time.sleep(1)


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        pass
