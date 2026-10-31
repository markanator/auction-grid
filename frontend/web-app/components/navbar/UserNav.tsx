"use client";
import React from "react";
import { User } from "next-auth";
import { signOut } from "next-auth/react";
import { Dropdown, DropdownDivider, DropdownItem } from "flowbite-react";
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
      <DropdownItem icon={Files} onClick={setSeller}>
        My Auctions
      </DropdownItem>
      <DropdownItem icon={Trophy} onClick={setWinner}>
        Auctions won
      </DropdownItem>
      <DropdownItem icon={Car}>
        <Link href="/auctions/new">Sell my car</Link>
      </DropdownItem>
      <DropdownItem icon={Settings}>
        <Link href="/session">Session (dev only)</Link>
      </DropdownItem>
      <DropdownDivider />
      <DropdownItem
        icon={LogOut}
        onClick={() => signOut({ callbackUrl: "/" })}
      >
        Sign out
      </DropdownItem>
    </Dropdown>
  );
}

export default UserNav;
