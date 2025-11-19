import { createContext, useContext, useEffect, useState } from "react"
import { useCurrentUser } from "./useCurrentUser"
import { useLogOut } from "./useLogOut";
const AuthContext = createContext();

export const AuthProvider = ({ children }) => {
    const { getCurrentUser, user } = useCurrentUser();
    const { logout } = useLogOut();
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        const fetchUser = async () => {
            try {
                await getCurrentUser();
            } finally {
                setLoading(false);
            }
        };
        fetchUser();
    }, []);

    if (loading) return <div>Loading...</div>;

    return (
        <AuthContext.Provider value={{ user, logout }}>
            {children}
        </AuthContext.Provider>
    );
};

export const useAuth = () => useContext(AuthContext);