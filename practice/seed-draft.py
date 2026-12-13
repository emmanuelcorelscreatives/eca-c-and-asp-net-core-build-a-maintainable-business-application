#!/usr/bin/env python3
"""Register, inspect, or seed a request in the disposable loopback learner lab."""
import argparse
from getpass import getpass
import http.cookiejar
import json
from urllib.error import HTTPError
from urllib.parse import urlsplit
from urllib.request import HTTPCookieProcessor, HTTPRedirectHandler, ProxyHandler, Request, build_opener


class LoopbackRedirects(HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        source, target = urlsplit(req.full_url), urlsplit(newurl)
        if (source.scheme, source.netloc) != (target.scheme, target.netloc):
            raise ValueError("Refusing a redirect outside this lab origin")
        return super().redirect_request(req, fp, code, msg, headers, newurl)


def new_client():
    return build_opener(ProxyHandler({}), LoopbackRedirects(), HTTPCookieProcessor(http.cookiejar.CookieJar()))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("base", help="Loopback origin printed by dotnet run, e.g. http://127.0.0.1:54721")
    parser.add_argument("--email", required=True, help="A disposable @example.test account")
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--register", action="store_true", help="Register only; does not grant a role")
    mode.add_argument("--identity-check", action="store_true", help="Check stable cookie identity and logout, no workflow writes")
    args = parser.parse_args()
    base = args.base.rstrip("/")
    parts = urlsplit(base)
    if (parts.scheme != "http" or parts.netloc != f"127.0.0.1:{parts.port}" or
            parts.port is None or parts.path or parts.query or parts.fragment):
        parser.error("use exactly http://127.0.0.1:<port>")
    if not args.email.lower().endswith("@example.test"):
        parser.error("use a disposable @example.test account")
    client = new_client()
    credentials = {"email": args.email, "password": getpass("Disposable fixture password: ")}

    def call(session, path, expected, value=None, token=None):
        headers = {"Content-Type": "application/json"} if value is not None else {}
        if token is not None:
            headers["RequestVerificationToken"] = token
        req = Request(base + path, json.dumps(value).encode() if value is not None else None, headers)
        try:
            with session.open(req, timeout=10) as response:
                status, body = response.status, response.read()
        except HTTPError as error:
            status, body = error.code, b""
            error.close()
        if status != expected:
            raise SystemExit(f"{req.get_method()} {path}: expected HTTP {expected}; got {status}")
        return json.loads(body) if body and status < 400 else None

    def auth_token():
        return call(client, "/auth/token", 200)["token"]

    if args.register:
        call(client, "/demo-identity/register", 200, credentials, auth_token())
        print("Registered local account (no Reviewer role granted).")
        return
    who = "/auth/whoami"
    call(client, who, 401)
    call(client, "/demo-identity/login?useCookies=true", 200, credentials, auth_token())
    if args.identity_check:
        first, second = call(client, who, 200), call(client, who, 200)
        if not first["userId"] or first != second:
            raise RuntimeError("Expected the same authenticated account on both requests")
        call(new_client(), who, 401)
        call(client, "/demo-identity/logout", 204, {}, auth_token())
        call(client, who, 401)
        print(f"Stable ID across two cookie requests; Reviewer={first['reviewer']}; no cookie and signed out both 401.")
        return

    token = call(client, "/api/token", 200)["token"]
    draft = call(client, "/api/requests", 201, {"title": "Monitor replacement", "lines": [
        {"description": "Monitor", "quantity": 2, "unitPrice": 125.50},
    ]}, token)
    path = "/api/requests/" + draft["id"]
    call(client, path + "/submit", 200, {"version": draft["version"], "reason": "Ready for review"}, token)
    current = call(client, path, 200)
    if current["status"] != "Submitted" or current["total"] != 251 or len(current["history"]) != 2:
        raise RuntimeError("Unexpected submitted state")
    call(client, "/demo-identity/logout", 204, {}, auth_token())
    print("Submitted; total 251.00; two audit entries (Created and submit)")
    print(base + "/Admin/Requests/Review/" + draft["id"])


if __name__ == "__main__":
    main()
