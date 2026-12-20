"""Optional community leaderboard. Run behind an HTTPS gateway with rate limits."""
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs
import re
import sqlite3
import os

def submit(body, path):
    data = parse_qs(body, strict_parsing=True)
    if set(data) != {'alias','score'} or any(len(v)!=1 for v in data.values()):
        raise ValueError()
    alias, raw = data['alias'][0], data['score'][0]
    if not re.fullmatch('City-[0-9A-F]{12}', alias) or not re.fullmatch('[0-9]{1,3}', raw) or int(raw)>100:
        raise ValueError()
    score = int(raw)
    con = sqlite3.connect(path, timeout=3)
    try:
        with con:
            con.execute('CREATE TABLE IF NOT EXISTS scores (alias TEXT PRIMARY KEY, value INTEGER NOT NULL)')
            con.execute('INSERT INTO scores VALUES (?,?) ON CONFLICT(alias) DO UPDATE SET value=excluded.value',(alias,score))
            rank, total = con.execute('SELECT 1+COUNT(CASE WHEN value>? THEN 1 END), COUNT(*) FROM scores',(score,)).fetchone()
            top = con.execute('SELECT alias, value FROM scores ORDER BY value DESC,alias LIMIT 3').fetchall()
            return f'Rank {rank} of {total}   /   '+ '   '.join(f'{a} {s}' for a,s in top)
    finally:
        con.close()

class Board(BaseHTTPRequestHandler):
    def log_message(self,*args):
        pass
    def do_POST(self):
        try:
            length = int(self.headers.get('Content-Length','0'))
            if self.path!='/scores' or not 0<length<=100:
                raise ValueError()
            payload=submit(self.rfile.read(length).decode('ascii'),os.environ.get('CIVIC_DB','league.sqlite')).encode('ascii')
        except (ValueError, UnicodeError):
            return self.send_error(400)
        except sqlite3.Error:
            return self.send_error(503)
        self.send_response(200)
        self.send_header('Content-Type','text/plain')
        self.send_header('Content-Length',str(len(payload)))
        self.end_headers()
        self.wfile.write(payload)
if __name__=='__main__':
    ThreadingHTTPServer(('127.0.0.1',8787),Board).serve_forever()
