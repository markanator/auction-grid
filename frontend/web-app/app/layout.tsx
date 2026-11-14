import type { Metadata } from "next";
// import { Inter } from 'next/font/google'
import "./globals.css";
import { ThemeModeScript } from "flowbite-react";
import Navbar from "~/components/navbar/Navbar";
import ToasterProvider from "~/components/ToastProvider";

// const inter = Inter({ subsets: ['latin'] })

export const metadata: Metadata = {
  title: "Car Auctions | By Mark Ambro",
  description:
    "MVP car auctions site made with .NET 8 Microservices and Next.js",
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en" suppressHydrationWarning>
      <head>
        <ThemeModeScript />
      </head>
      <body>
        <ToasterProvider />
        <Navbar />
        <main className="container mx-auto px-5 pt-10">{children}</main>
      </body>
    </html>
  );
}
