"use client";
import React from "react";
import { User } from "next-auth";
import { signOut } from "next-auth/react";
import { Dropdown } from "flowbite-react";
import { Car, Files, LogOut, Settings, Trophy } from "lucide-react";
import { usePathname, useRouter } from "next/navigation";
import { useParamsStore } from "~/hooks/useParamsStore";
import Link from "next/link";

type Props = {
  user: User;
};

function UserNav({ user }: Props) {
  const router = useRouter();
  const pathname = usePathname();
  const setParams = useParamsStore((state) => state.setParams);

  function setWinner() {
    setParams({ winner: user.username, seller: undefined });
    if (pathname !== "/") router.push("/");
  }

  function setSeller() {
    setParams({ seller: user.username, winner: undefined });
    if (pathname !== "/") router.push("/");
  }

  return (
    <Dropdown inline label={`Welcome ${user.name}`}>
      {/* @ts-expect-error */}
      <Dropdown.Item icon={Files} onClick={setSeller}>
        My Auctions
      </Dropdown.Item>
      {/* @ts-expect-error */}
      <Dropdown.Item icon={Trophy} onClick={setWinner}>
        Auctions won
      </Dropdown.Item>
      {/* @ts-expect-error */}
      <Dropdown.Item icon={Car}>
        <Link href="/auctions/create">Sell my car</Link>
      </Dropdown.Item>
      {/* @ts-expect-error */}
      <Dropdown.Item icon={Settings}>
        <Link href="/session">Session (dev only)</Link>
      </Dropdown.Item>
      <Dropdown.Divider />
      <Dropdown.Item
        // @ts-expect-error
        icon={LogOut}
        onClick={() => signOut({ callbackUrl: "/" })}
      >
        Sign out
      </Dropdown.Item>
    </Dropdown>
  );
}

export default UserNav;
