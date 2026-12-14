import datetime as dt
import os
import random
import shutil
import sqlite3
import sys
import time
from pathlib import Path

DATA = Path(os.environ["LOCALAPPDATA"]) / "User Name" / "com.ididthething.app" / "Data"
DB = DATA / "ididthething.db3"
BACKUP = DATA.parent / "run-app-backup"
NOTHING = BACKUP / "NO_DATABASE_EXISTED"


def db_files():
    return [p for p in DATA.glob("ididthething.db3*")]


def backup():
    if BACKUP.exists():
        sys.exit(f"Backup already exists at {BACKUP}; run restore first.")
    BACKUP.mkdir()
    files = db_files()
    if not files:
        NOTHING.touch()
    for f in files:
        shutil.move(str(f), BACKUP / f.name)
    print(f"Backed up {len(files)} file(s) to {BACKUP}")


def restore():
    if not BACKUP.exists():
        sys.exit("No backup to restore.")
    for f in db_files():
        f.unlink()
    for f in BACKUP.iterdir():
        if f != NOTHING:
            shutil.move(str(f), DATA / f.name)
    shutil.rmtree(BACKUP)
    print("Restored the original database" if any(db_files()) else "Removed the test database (none existed before)")


def seed():
    if not DB.exists():
        sys.exit("Database not found; launch the app once so it runs migrations.")
    db = sqlite3.connect(DB)
    if db.execute("select count(*) from Entries").fetchone()[0] and "--force" not in sys.argv:
        sys.exit("Entries already exist; refusing to seed without --force.")
    random.seed(7)
    for r in ["Alice Moreno", "Ben Ito", "Carla Diaz"]:
        db.execute("insert or ignore into Reps(Name, IsRemoved) values (?, 0)", (r,))
    for k in ["rush", "backorder", "freight", "sample", "followup", "warranty"]:
        db.execute("insert or ignore into Keywords(Value) values (?)", (k,))
    rep_ids = [r[0] for r in db.execute("select Id from Reps")]
    kw_ids = [r[0] for r in db.execute("select Id from Keywords")]
    inboxes = ["Personal", "Contract", "Mb"]
    tasks = ["Order", "Tracking", "Inventory", "Other"]
    msgs = ["ShowroomResponse", "Cc", "Redirected", "AutoReplied", "DuplicateRequest", "Other"]
    now = dt.datetime.now().astimezone()
    days = [0] * 4 + [1] * 3 + [d for d in range(2, 15) if (now - dt.timedelta(days=d)).weekday() < 5 for _ in range(5)] + [400, 401]
    for d in days:
        local = (now - dt.timedelta(days=d)).replace(
            hour=random.randint(8, 16), minute=random.randint(0, 59), second=random.randint(0, 59), microsecond=0)
        if d == 0:
            local = min(local, now - dt.timedelta(minutes=random.randint(5, 120)))
        utc = local.astimezone(dt.timezone.utc).strftime("%Y-%m-%d %H:%M:%S")
        is_task = random.random() < 0.5
        cur = db.execute(
            "insert into Entries(Inbox, LoggedAt, MessageType, RepId, SaleOrderNumber, TaskType) values (?,?,?,?,?,?)",
            (random.choice(inboxes), utc, None if is_task else random.choice(msgs),
             random.choice([None, *rep_ids]),
             str(random.randint(100000, 999999)) if random.random() < 0.6 else None,
             random.choice(tasks) if is_task else None))
        for kid in random.sample(kw_ids, random.randint(0, 3)):
            db.execute("insert into EntryKeywords values (?, ?)", (cur.lastrowid, kid))
    db.commit()
    print(f"Seeded {len(days)} entries; total now {db.execute('select count(*) from Entries').fetchone()[0]}")


def lock():
    seconds = int(sys.argv[2]) if len(sys.argv) > 2 else 60
    db = sqlite3.connect(DB, isolation_level=None)
    db.execute("BEGIN EXCLUSIVE")
    print(f"Locked for {seconds}s", flush=True)
    time.sleep(seconds)
    db.execute("ROLLBACK")
    print("Unlocked")


def query():
    db = sqlite3.connect(DB)
    for row in db.execute(sys.argv[2]):
        print(row)


def where():
    print(DB)


COMMANDS = {"backup": backup, "restore": restore, "seed": seed, "lock": lock, "query": query, "where": where}

if len(sys.argv) < 2 or sys.argv[1] not in COMMANDS:
    sys.exit(f"usage: db.py {{{'|'.join(COMMANDS)}}} [args]")
COMMANDS[sys.argv[1]]()
