import React from 'react'
import {CarFront} from 'lucide-react'

function Navbar() {
  return (
    <header className='sticky top-0 z-50 flex justify-between bg-white p-5 items-center text-gray-800 shadow-md'>
      <div className='flex items-center gap-2 text-3xl font-semibold text-red-500'>
        <CarFront />
        <div>Car Auctions</div>
      </div>
      <div>Search</div>
      <div>Login</div>
    </header>
  )
}

export default Navbar