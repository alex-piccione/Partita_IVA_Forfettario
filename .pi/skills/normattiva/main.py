import sys
import argparse
import re
import requests
from bs4 import BeautifulSoup
import html2text

class NormattivaToolbox:
    """
    A toolset for interacting with Normattiva.it to retrieve and process Italian laws.
    """

    def __init__(self, exa_api_key: str = None):
        self.exa_api_key = exa_api_key
        self.base_url = "https://www.normattiva.it"

    def unencode_urn_nri_url(self, url: str) -> str:
        """
        Correct the URN:NRI URL because encoded versions often fail when accessed directly.
        Replaces %3A (:), %3B (;), and %21 (!) with their original characters.
        """
        if "%3A" in url or "%3B" in url or "%21" in url:
            url = url.replace("%3A", ":").replace("%3B", ";").replace("%21", "!")
        return url

    def get_law_markdown(self, url: str) -> str:
        """
        Fetches the HTML content of a Normattiva page and converts it to Markdown.
        Handles both direct links and URI-res links.
        """
        target_url = self.unencode_urn_nri_url(url)
        print(f"[INFO] Fetching law from: {target_url}")
        
        try:
            headers = {
                'User-Agent': 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36'
            }
            response = requests.get(target_url, headers=headers, timeout=15)
            response.raise_for_status()
            
            soup = BeautifulSoup(response.text, 'html.parser')
            
            # Basic cleaning: remove scripts and styles
            for script_or_style in soup(["script", "style"]):
                script_or_style.decompose()

            # Convert to markdown
            h = html2text.HTML2Text()
            h.ignore_links = False
            h.body_width = 0 # No line wrapping
            
            markdown_content = h.handle(str(soup))
            return f"# Source: {target_url}\n\n{markdown_content}"

        except Exception as e:
            return f"[ERROR] Failed to fetch/convert law: {str(e)}"

    def search(self, query: str) -> list:
        """
        Searches for laws on normattiva.it using EXA AI.
        Returns a list of cleaned dictionaries containing title and URL.
        """
        if not self.exa_api_key:
            return [{"error": "EXA_API_KEY is required for searching."}]

        print(f"[INFO] Searching for '{query}' on normattiva.it...")
        
        # Using Exa API to find results specifically within normattiva.it
        search_url = "https://api.exa.ai/search"
        payload = {
            "query": f"{query} site:normattiva.it",
            "num_results": 5
        }
        headers = {
            "Authorization": f"Bearer {self.exa_api_key}",
            "Content-Type": "application/json"
        }

        try:
            response = requests.post(search_url, json=payload, headers=headers, timeout=15)
            response.raise_for_status()
            data = response.json()
            
            results = []
            for result in data.get('results', []):
                original_url = result.get('url', '')
                cleaned_url = self.unencode_urn_nri_url(original_url)
                results.append({
                    "title": result.get('title'),
                    "url": cleaned_url,
                    "score": result.get('score')
                })
            return results

        except Exception as e:
            return [{"error": f"Search failed: {str(e)}"} ]

def main():
    parser = argparse.ArgumentParser(description="Normattiva Local Skill")
    subparsers = parser.add_subparsers(dest="command", help="Commands")

    # Subcommand: clean
    clean_parser = subparsers.add_parser("clean", help="Unencode an encoded URL")
    clean_parser.add_argument("--url", required=True, help="The encoded URL")

    # Subcommand: fetch
    fetch_parser = subparsers.add_parser("fetch", help="Fetch law as Markdown")
    fetch_parser.add_argument("--url", required=True, help="The Law URL")

    # Subcommand: search
    search_parser = subparsers.add_parser("search", help="Search via Exa AI")
    search_parser.add_argument("--query", required=True, help="Search term")
    search_parser.add_argument("--api-key", required=False, help="Exa API Key")

    args = parser.parse_args()
    toolbox = NormattivaToolbox(exa_api_key=args.api_key if args else None)

    if args.command == "clean":
        print(toolbox.unencode_urn_nri_url(args.url))
    elif args.command == "fetch":
        print(toolbox.get_law_markdown(args.url))
    elif args.command == "search":
        results = toolbox.search(args.query)
        import json
        print(json.dumps(results, indent=2))
    else:
        parser.print_help()

if __name__ == "__main__":
    main()
