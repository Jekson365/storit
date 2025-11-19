import { useEffect, useState } from "react";
import { useCurrentFolder } from "../hooks/folders/useCurrentFolder";
import { useAuth } from "../hooks/auth/AuthProvider";
import { Stack } from "@mui/material";
import NewImage from "../../shared/modals/NewImage";
import { useLogOut } from "../hooks/auth/useLogOut";
import Upload from "../../../public/upload.svg";
import Images from "../images/Images";
import CloseIcon from "@mui/icons-material/Close";
import { useDeleteFolder } from "../hooks/folders/useDeleteFolder";
import ConfirmDialog from "../../shared/modals/ConfirmDialog"; // 👈 import reusable dialog
import { PrimaryColor } from "../../Config";

export const FolderImages = () => {
  const { removeFolder } = useDeleteFolder();
  const [open, setOpen] = useState(false);
  const [confirmOpen, setConfirmOpen] = useState(false);
  const { logout } = useLogOut();
  const Guid = location.href.split("/")[4];
  const { getCurrentFolder, result, loading } = useCurrentFolder();
  const [page,setPage] = useState(1)
  const { user } = useAuth();

  useEffect(() => {
    getCurrentFolder({ userId: user.id, guid: Guid,page: page });
  }, [open,page]);

  useEffect(()=> {
    console.log(page)
  },[page])

  const handleDelete = async () => {
    const res = await removeFolder(Guid);
    if (res.status === 204) {
      window.location.href = "/";
    }
  };

  const Pagination = () => {
    if (!result) return null;

    const totalPages = Math.ceil(result.data.count / 21,2);
    return (
      <Stack direction={'row'} style={{marginTop:"15px"}} gap={'10px'}>
        {Array.from({ length: totalPages }).map((_, i) => {
          const pg = i + 1;

          return (
            <div
              style={{
                background:page == i + 1 ?  "white" : null,
                color:page == i + 1 ?  PrimaryColor : null
              }}
              key={`${pg}-${page}`}  
              className={`pagi ${pg === page ? "active" : ""}`}
              onClick={() => {
                if (pg !== page) setPage(pg);
              }}
            >
              {pg}
            </div>
          );
        })}
      </Stack>
    );
  };


  return (
    <>
      <NewImage open={open} setOpen={setOpen} />

      <ConfirmDialog
        open={confirmOpen}
        title="ფოლდერის წაშლა"
        message="დარწმუნებული ხართ, რომ გსურთ ამ ფოლდერის წაშლა?"
        confirmText="წაშლა"
        cancelText="გაუქმება"
        onConfirm={() => {
          handleDelete();
          setConfirmOpen(false);
        }}
        onClose={() => setConfirmOpen(false)}
      />

      <div className="in-center">
    
        {!loading && <Images Pagination={Pagination} data={result} />}
        <div className="controls">
        <Stack
            direction="column"
            gap="20px"
            alignItems="center"
            position="relative"
          >
            <div className="user-info">
              <Stack direction="column" alignItems="flex-start">
                <p
                  style={{color:PrimaryColor,fontWeight:"bold"}}
                >{user?.username}</p>
                {/* <div className="limit">
                  <div className="filled"></div>
                </div> */}
                <div className="logout" onClick={logout}>
                  გასვლა
                </div>
              </Stack>
            </div>
            {user.space < user.maxSpace && (<>
            <div className="control" onClick={() => setOpen(true)}>
              <img src={Upload} />
            </div>
            </>)}

            <div
              className="control delete-folder-icon"
              onClick={() => setConfirmOpen(true)}
            >
              <CloseIcon style={{ fontSize: "30px" }} />
            </div>
          </Stack>
        </div>
          
      </div>
    </>
  );
};
