"""
VarifyScout.exe'yi Cloudflare R2'ye S3-uyumlu API ile yükler (dashboard'un 300MB
drag-and-drop sınırını aşmak için). Kimlik bilgilerini terminalde gizli (gizli
karakter olarak) sorar, hiçbir yere yazmaz/kaydetmez.

Kullanım (services/scout-api klasöründe):
    venv\Scripts\python.exe upload_to_r2.py
"""
import getpass

import boto3

BUCKET_NAME = "varify-media"
OBJECT_KEY = "VarifyScout.exe"
FILE_PATH = "dist/VarifyScout.exe"


def main():
    account_id = input("R2__AccountId: ").strip()
    access_key_id = input("R2__AccessKeyId: ").strip()
    secret_access_key = getpass.getpass("R2__SecretAccessKey (yazarken görünmez): ").strip()

    client = boto3.client(
        "s3",
        endpoint_url=f"https://{account_id}.r2.cloudflarestorage.com",
        aws_access_key_id=access_key_id,
        aws_secret_access_key=secret_access_key,
        region_name="auto",
    )

    print(f"Yükleniyor: {FILE_PATH} -> r2://{BUCKET_NAME}/{OBJECT_KEY} ...")
    client.upload_file(FILE_PATH, BUCKET_NAME, OBJECT_KEY)
    print("Yükleme tamamlandı.")


if __name__ == "__main__":
    main()
