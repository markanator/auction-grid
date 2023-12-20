import React from "react";
import SearchInput from "./SearchInput";
import Logo from "./Logo";
import LoginButton from "./Login";
import { getCurrentUser } from "~/app/_actions/authActions";
import UserNav from "./UserNav";

async function Navbar() {
  const user = await getCurrentUser();
  return (
    <header className="sticky top-0 z-50 flex justify-between bg-white p-5 items-center text-gray-800 shadow-md">
      <Logo />
      <SearchInput />
      {user ? <UserNav user={user} /> : <LoginButton />}
    </header>
  );
}

export default Navbar;
